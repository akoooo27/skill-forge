# Test failure boundaries outside the unit suite

Run individual commands from this directory with the .NET 11 SDK and ASP.NET Core runtime. Use a disposable checkout, NuGet restore and synthetic data. These optional drills start child processes or local IPv4 listeners. They never require a provider account. Each exits unsuccessfully on an unexpected outcome. Keep the [fast checks](Guide.md) as the first line of verification.

## Restart a payment worker

```sh
cd -P .
dotnet run --project Recovery -c Release
```

Use the physical path for the first build. On macOS with SDK 11.0.101, building under a temporary directory reached via `/var` mixed logical and resolved project paths. The version 1 worker could not load `Clients`. Switching to the resolved path with `cd -P .` and building a clean copy fixed the dependency list. The regression runner resolves its temporary directory automatically.

The [parent](Recovery/Program.cs) keeps a loopback payment ledger alive while it kills only the worker it launched. It waits for a specific checkpoint or server-side commit before killing, then waits for exit. Each [replacement process](Recovery/Worker.cs) opens the same temporary SQLite file. In the first eight scenarios two contenders report ready before either can try recovery. After both exit, the driver runs settlement lookup, normal redelivery and another recovery. It checks the durable state immediately after the crash, before lookup and after redelivery.

| Crash and contract | Expected POSTs | Expected business state |
|---|---:|---|
| After claim, before send, no key | 0 | Unknown. Even a real zero-send history cannot be inferred from a pending claim and an empty report alone. |
| After provider commit, reply withheld, no key | 1 | Confirmed by the matching settlement. |
| Same commit with a live key, killed before recording the failure | 1 | No failure evidence. Resolve by lookup. |
| Recorded lost reply, no key | 1 | Only lookup can resolve the charge. |
| Recorded lost reply, live key | 2 | One recovery wins. Identical key and bytes, one remote effect and one local confirmation. |
| Recorded lost reply, restart clock advanced 25 hours | 1 | No replay past the stored cutoff. Confirm from settlement. |
| During the local transaction, no key | 1 | Both local changes roll back together. Reconcile once. |
| After local commit, before acknowledgment, keyed | 1 | Return the saved outcome. No second request or confirmation. |
| Inconclusive HTTP reply, live key (409, 202, unexpected 200 or 503) | 1 per case | Two contenders and redelivery cannot reopen dispatch. An empty settlement leaves the intent pending. |
| Pending or partial lookup (202 or 206) echoes a matching reference and amount | 1 per case | Zero provider charges and zero local confirmations. The intent stays unknown and lookup only. |
| Version 1 loses a reply, version 2 has a different JSON writer | 2 | The provider sees the same key and original bytes twice, with one charge and one local confirmation. |
| Same upgrade, but the snapshot is missing, changed or belongs to another amount | 1 per case | Block replay before claiming it. Only the final report confirms the existing charge. |
| Original and keyed recovery both lose their replies | 2 | Two persisted claims, one effect. Refuse another recovery even before lookup. Reconcile once. |
| Lookup-only mode saved, then another crash after receiving the report | 1 | A live key cannot reopen dispatch. Read the report again and confirm once. |
| Two reconcilers with one empty and one positive report | 1 | Both HTTP lookups can be in flight while another worker checks the claim. No transaction blocks the check. Exactly one confirmation. |
| Two reconcilers, both with positive evidence | 1 | Both may try to record success. Only one conditional state transition can insert the confirmation. |

The [journal](Recovery/Journal.cs) stores one immutable intent, including reference, amount, key and absolute cutoff. A conditional update grants the initial send or a single recovery. The claim commits before HTTP. A separate transaction commits the final result and unique local confirmation. Once lookup begins, even a missing report keeps dispatch closed. The worker uses [the same consumer](Clients/Payments.cs) as the in-memory tests. The simulated transport drops a real loopback success and raises `ResponseEnded` in the lost-reply cases. The worker must persist `ReplyLost` before exit. The supervisor waits for exit, then two contenders race to replace that evidence with `InFlight`. Only a single claim with a live key, time to spare and no lookup may win. The provider must atomically coalesce even an overlapping original. A claim with no subsequent evidence or an `Inconclusive` reply never authorizes another POST. Other providers require their own classification.

The [version 1 executable](RecoveryV1/Program.cs) writes indented JSON with the amount first. The [version 2 writer](Clients/Payments.cs) puts the reference first and omits indentation. They share the transport and journal schema. The drill proves their default encodings differ before permitting recovery. The journal stores synthetic business data as a BLOB. Before granting a claim, it enforces a 1 KiB limit and verifies the SHA-256 digest and the exact fields. Whitespace drift breaks the digest. A different amount fails even with a matching digest. This detects accidental changes in a trusted store. Protect access, retention and sensitive data separately. For legacy records lacking snapshots, migrate the schema with nullable fields and route uncertain writes to lookup. Never backfill guessed wire bytes.

The local store uses short synchronous transactions and a lock timeout. No database transaction spans HTTP. Reproduce this with the application's real database, failure detector, account and currency checks, serializer compatibility, and a durable recovery owner. The example has one merchant, region and currency. Its cutoff is 23 hours for a 24-hour contract. Only the client clock advances in the expiry case. This does not model a provider restart, machine power loss, schema migration, distributed leases or downstream fulfillment. A unique local row cannot prove that an external shipment occurred once.

## Load a slow dependency

```sh
dotnet run --project Load -c Release
dotnet run --project Load -c Release -- --long
```

The [load driver](Load/Program.cs) schedules arrivals independently of completions against two loopback routes with the [registered policies](Clients/Registration.cs). Every fifth call reads the healthy catalog. Overall demand rises from 10/s to 20/s and falls back to 10/s. Ratings occupy a slot for roughly 35 ms, then 420 ms, then 35 ms. During overload, about 16 ratings/s compete for two slots capable of roughly 2 / 0.420 ≈ 4.8/s. Immediate local rejection is intentional. A waiting queue would hide pressure until callers expire.

- The short schedule offers 133 calls over 10.1 s. The longer schedule doubles phase durations at the same rates. Both require baseline success, overload shedding, a peak of two active ratings, all catalog calls successful and the last ten ratings successful after recovery. A few early recovery calls may encounter work still draining.
- Reconcile logical starts with server arrivals plus local rejections. Inspect accepted-call p50/p95/p99, catalog p95 per phase and schedule lag. High lag means the generator failed to deliver the intended timing. Cold connections and tiny sample sizes affect the percentiles. A low latency among admitted calls alone can conceal rejection.
- In an authorized staging environment use measured traffic and size distributions, a separate generator, real replica counts, bursts, cold DNS, deadlines and slow bodies. Set explicit abort limits for error rate, saturation, cost and unrelated traffic. Record queue depth, memory, connection reuse and recovery time. Never point this drill at a live dependency. Loopback results cannot size production.

## Inject HTTP failures with Dev Proxy

Use Python 3.9+ with an existing [Microsoft Dev Proxy 4.1.0 release](https://github.com/dotnet/dev-proxy/releases/tag/v4.1.0) and its bundled plugins. Keep it outside the repository. If the executable is already on PATH omit the option.

```sh
python3 Proxy/run.py --devproxy /absolute/path/to/devproxy
```

The [launcher](Proxy/run.py) checks the version, builds the client, starts its own proxy and management API on temporary loopback ports, and shuts down the child on success or failure. It disables system proxy registration and certificate installation and keeps proxy output private. The [configuration](Proxy/devproxyrc.json) scopes interception to plain HTTP on `resilience.invalid`, blocks unmatched watched requests and delays only the stock route. Only the four named clients in the [probe](Proxy/Program.cs) use this proxy. Do not run this configuration as a system proxy or attach live credentials.

[Scripted responses](Proxy/mocks.json) produce a catalog 503 → 200, a persistent 503 ending after two sends, a 429 → 200 HEAD with a one-second minimum wait and one payment POST returning 503 with unknown outcome. The stock control receives 200 after about 800 ms. With its 250 ms deadline the real stock operation cancels before headers. The observer reports 0 for that missing response. Timing checks allow 10 ms tolerance on server waits and a 220–799 ms window for cancellation. Use the virtual-time tests for exact boundaries.

If startup fails, check the release version, plugin folder, executable permissions and local port availability. If the first sequence fails, verify interception before diagnosing retry logic. A synthetic 503 says nothing about commit. Use the [restart drill](#restart-a-payment-worker) to check effects. HTTPS trust, external proxies and production DNS require separate verification.

## Inspect a running ASP.NET Core host

```sh
dotnet run --project Host -c Release
```

The [host](Host/Program.cs) runs two ASP.NET Core applications in succession. Both use the same Aspire [service defaults project](Host/ServiceDefaults/ServiceDefaults.csproj) and [registration](Host/ServiceDefaults/Extensions.cs). Incoming requests go through Kestrel. Microsoft.Extensions.ServiceDiscovery resolves `http://partner/` to the configured loopback destination. A recording primary handler verifies the resolved authority before injecting faults. The SDK loop is a stand-in. No Aspire orchestrator, cloud service or actual supplier SDK is required.

- **Inherited** — A global standard handler with one retry and a simulated SDK with one retry can issue four sends for a single lookup. The first three receive 503. A second client adds a 100 ms inner timeout. The inherited handler retries that timeout, so the stalled transport observes two cancellations.
- **Scoped** — Keep discovery global. Only the catalog retries one approved GET failure. One SDK call now sends twice. The slow client times out once. The charge path retains the host signature and sends once. Cancel the inbound call after dispatch and require the outbound transport to observe cancellation before the separate five-second deadline.

The two snapshots are for comparison. Never add the stacked configuration to reproduce an incident in production. In an existing host, inspect imported defaults, SDK constructors and final registration order before deciding which layer to narrow. Check every affected client when moving a global handler. The zero delay isolates counts. Choose backoff and headroom separately.

## Inspect exported traces and metrics

```sh
dotnet run --project Telemetry -c Release
```

The [OpenTelemetry drill](Telemetry/Program.cs) uses real sockets, a local 503 → 200 server, a logical parent activity, an inner attempt handler and HTTP instrumentation. The in-memory exporter is for tests. Verify one logical span, two ordered attempts and two HTTP children in one trace. Compare the application retry counter, Polly OnRetry, HTTP duration count and actual ingress. Those signals can diverge if a caller cancels during backoff.

The drill sends synthetic query and header values and receives a synthetic payload. A processor before export keeps only approved span attributes. An independent exporter without the processor must expose the injected test leaks. The checked path scans span attributes, events, links and metric dimensions for the markers. This scoped test cannot certify unrelated logging providers, baggage propagation, collector transforms, encrypted transport or downstream storage. Keep sensitive data out of instrumentation at the source. Run equivalent checks at the actual export boundary.

## Verify a package upgrade

```sh
dotnet build Compatibility -c Release -warnaserror
dotnet run --project Compatibility -c Release --no-build -f net11.0
dotnet run --project Compatibility -c Release --no-build -f net10.0
dotnet run --project Compatibility -c Release --no-build -f net8.0
```

The .NET 11 SDK builds all targets. Each run requires its corresponding runtime. The [matrix](Compatibility/Compatibility.csproj) pins one HTTP package per target. The [probe](Compatibility/Program.cs) verifies method helper availability, effective timeouts and actual send counts on persistent 503. Its inert transport sets Retry-After to zero for speed. The unguarded POST is a deliberate failing design. Keep the 8.x path for legacy diagnosis only. See the [measured differences](../dotnet.md#package-compatibility).

## Trace a real SDK

```sh
dotnet run --project Sdk -c Release
```

The [BlobClient exercise](Sdk/Program.cs) routes a metadata HEAD through Azure.Core's `HttpClientTransport` and an actual factory handler. The terminal handler checks method and destination. No Azure account is involved. Two additional retries in each layer multiply persistent 503s to nine sends. Setting the SDK's `Retry.MaxRetries` to zero leaves the HTTP handler in charge and the scripted third attempt succeeds. Cancelling on the first send stops both layers. Delays are zero only for counting. This does not measure Azure latency or cover multipart uploads, redirects, token refresh or regional failover.

## Share a retry allowance

```sh
dotnet run --project Fleet -c Release
```

The [coordinator](Fleet/Program.cs) serves loopback 503s and releases competing child processes at a barrier after each original read. Four workers send two originals each. A replacement and a restarted worker each send two more in the same logical window. The local policy grants each fresh process one extra send. The shared policy grants two for the whole window, equivalent to two initially planned workers with one each.

| Limit | Four workers | Replacement | Restart | Total for 12 originals | New window, two originals |
|---|---:|---:|---:|---:|---:|
| Local | 12 | 3 | 3 | 18 | 3 |
| Shared | 10 | 2 | 2 | 14 | 4 |

A single conditional SQLite upsert allocates a permit before HTTP. In the missing-store control both originals run without retries. The window identity is supplied centrally. This models overlapping demand and new process lifetimes in one accounting window, with no wall-clock rate guarantee. SQLite is a single-machine stand-in. Production needs bounded coordinator latency, atomic allocation across nodes, explicit burst semantics, safe window expiry and separate original-traffic limits. See [fleet arithmetic](../budgets.md#enforce-an-aggregate-allowance).

## Saturate an HTTP2 connection

```sh
dotnet run --project Http2 -c Release
```

The [loopback server](Http2/Program.cs) permits two simultaneous HTTP/2 streams. Both original requests reach Kestrel on one connection and wait behind gates. Observe the third and fourth in client instrumentation without corresponding server arrivals. Cancel the fourth. Free one stream, verify the third response and check one connection ID, three server arrivals, a server peak of two and queue measurements. This uses cleartext HTTP/2 with exact version selection, no proxy and no TLS. Counts of queue samples and durations vary. Compare with real peer settings, intermediaries and slow readers before changing pools.

## Interrupt a transfer

```sh
dotnet run --project Transfers -c Release
```

The [scripted download](Transfers/Program.cs) breaks after 38 of 76 bytes. A suffix GET with the original strong validator returns bytes 38–75. Only the exact complete object is returned. A weak initial tag suppresses the second send. A changed tag, 200, 416 or wrong range leaves nothing published. These tests require identity coding, a known length, a 1 MiB staging limit, a three-second deadline and at most two GETs. Re-evaluate storage, atomic publication and digest requirements for a real file.

A one-shot upload loses its reply after the server reads all bytes. It stays unknown after one POST. The [session exercise](Transfers/UploadSession.cs) instead models an explicit offset protocol. An interrupted append stores half the bytes. HEAD establishes the next offset. A conditional suffix append either completes the bytes once or encounters a conflict and stops. The endpoint and header are fictional. Neither a generic Range request nor an arbitrary PATCH guarantees safe upload recovery. Verify ownership, expiry, concurrent writers and finalization independently.

## Reload a live pipeline

```sh
dotnet run --project Reload -c Release
```

The [reload exercise](Reload/Program.cs) holds a retry in flight through a real options change. It uses one factory client and keeps its handler alive. An isolated old circuit stays isolated while the admitted retry finishes. A valid replacement starts closed. Turning retries off omits the strategy, so a fresh 503 sends once without spending the remaining token. Turning retries on again spends that token, then a further 503 gets no retry. Six sends in total.

A final invalid change sets the raw maximum to 99 outside the allowed 0–1 range. The builder rejects the replacement. The last valid pipeline, isolated before that change, still rejects the probe without a send. The monitor value alone cannot establish effective behavior. The guide's [configuration checks](../dotnet.md#trace-sdk-and-configuration-boundaries) explain what to verify in the host.
