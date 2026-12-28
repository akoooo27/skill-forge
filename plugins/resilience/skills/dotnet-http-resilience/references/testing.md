# Prove failure behavior

Use synthetic identities and disposable local dependencies. Keep probes out of production. Run the [executable cases](examples/Guide.md) or adapt one to the real host. Verify the resolved handler chain, including [shared Aspire defaults](examples/Drills.md#inspect-a-running-aspnet-core-host).

## Automated checks

Put the observer **inside** the policies at the primary handler. Capture method, destination, fake key, bytes, cancellation and timestamps per send. Return a new response with RequestMessage set. Script the failure sequence and assert the caller's result, actual sends, elapsed budget and downstream effects. A mock around the client can bypass the policy under test.

| Injection | Evidence to require |
|---|---|
| GET 503 then 200, persistent 503, 400 and TLS error | Correct number and spacing of sends, final outcome and no retry of ineligible failures. Count exhaustion separately from eventual success. |
| 429 with seconds or date, absent or invalid header, past date and very long wait | No early attempt. Re-evaluate remaining time. No delayed send after cancellation or exhaustion. |
| Slow connect, stalled headers, fast headers then a stuck or corrupt body | Correct timeout owner, total bound including body, cancellation observed inside I/O, disposal, no false success. |
| Cancellation before dispatch, in flight and during backoff | No later sends. Check token propagation, caller-visible cancellation and outstanding write state. |
| Partially consumed upload | Capture actual content. Suppress replay of a non-reconstructible stream. For eligible requests require identical complete business bytes and identity. |
| Hold all permits, add another caller, fail repeatedly, then recover | Peak active work and queue bound, prompt rejection, unaffected dependency, no sends while open, trial after break, reopen on failure and close on success. |
| Provider records effect then resets or never replies | Check the provider ledger separately from response counts. Verify the paths below. |

Use `FakeTimeProvider` for deadlines, delays and Polly builders that accept it. Advance after the operation reaches the controlled wait. Use gates instead of arbitrary sleeps, deterministic fault sequences and a separate real-time deadlock guard. When jitter remains enabled assert bounds and counts, never an exact random delay. A virtual clock does not change physical sockets, the system DNS resolver or every third-party timer.

Use the [optional drills](examples/Drills.md) for boundaries a scripted client alone cannot prove. Compare real SDK retries to transport counts, hold a send across configuration changes, race workers within one budget window and compare HTTP/2 queueing with actual server arrivals. For transfer failures compare the final bytes, unpublished staging and remote commit count.

### Commit first, lose the reply

Run both contracts against the same scenario. Persist intent A, let the fake append the charge, then throw a transport exception. First result must be unknown.

- Without deduplication, repeat delivery of A must leave **one POST and one charge**. Reconcile by a positive authoritative lookup or report. Test an inconclusive lookup separately. It must leave A pending.
- With documented atomic coalescing, permit a bounded recovery while the key is live. Assert **two POSTs, identical key and payload, one charge**, and the original receipt semantics. Repeat at expiry, on key/payload mismatch and with two simultaneous workers. Add a negative control where the provider ignores keys to ensure the ledger can detect a duplicate.
- In the real persistence integration restart between claim and send, after commit and before local save, and after local save before acknowledgment. Resolve the same identity and ensure fulfillment occurs once. Use the [worker crash drill](examples/Drills.md#restart-a-payment-worker) as a reference. Kill inside the local transaction too. After restart, a final result and its local confirmation must both be present or both absent.
- Compare a crash before recording a failure with a persisted eligible lost reply. Repeat after 409, 202, an unexpected success and a 503. A restart must preserve the original recovery decision. Check that only eligible attempts can consume the single keyed recovery.
- Crash again after an authorized recovery send, before lookup I/O and after reading the report. Race two reconcilers with conflicting visibility. Require no third POST, no reopening of dispatch after lookup starts and one recorded local decision. A missing report stays inconclusive.
- Return the correct reference and amount on a pending or partial lookup **without recording any charge**. Assert zero confirmations. Repeat with a broken report, conflicting rows and a later authoritative result. Test cancellation during lookup.
- Change serializers between dispatch and restart. Capture the original wire bytes, prove a fresh serialization differs, and compare the permitted replay byte for byte. Remove the stored body, alter whitespace or substitute another amount with its own valid digest. Each damaged case must prevent a second POST.
- Vary 429 and 503 independently of the method. Omit `Retry-After`, then send zero, positive seconds, a future HTTP-date and malformed text. Count sends for every case. A hint can constrain an eligible retry. It cannot make an unsafe charge eligible.

## Check the actual transport

A replacement primary handler cannot test what the replaced transport would do. The [Kestrel tests](examples/Tests/TransportTests.cs) keep the registered `SocketsHttpHandler`, disable proxy use for the test and target a random port on IPv4 loopback. They count actual server arrivals on redirects, abort after recording a charge and withhold the end of a receipt until the client returns. For a provider that requires the receipt, invert the final-status expectation and assert the outstanding operation remains unresolved.

## Repeatable load and proxy checks

[Exercise admission](examples/Drills.md#load-a-slow-dependency) at a fixed arrival rate independent of completions. Include a healthy route and a drain phase. Check actual server arrivals, active requests, local rejection, healthy-route latency and recovery. For streaming use [gated destinations](examples/Tests/DownloadTests.cs) to catch a permit that ends at headers.

[Run the scoped Dev Proxy probe](examples/Drills.md#inject-http-failures-with-dev-proxy) to check scripted 503s, 429 backoff and delayed headers on synthetic clients. This is separate from the random sandbox exercise below.

## Manual integration drills

Use a disposable loopback server or controlled proxy for wire behavior. Inject a close before headers, a truncated Content-Length, a slow chunk stream and a reset **after** a recorded effect. Compare server ingress with client spans. Repeat under a bounded concurrent workload. Synthetic 503s alone cannot prove anything about post-commit safety.

For [Microsoft Dev Proxy](https://learn.microsoft.com/en-us/microsoft-cloud/dev/dev-proxy/how-to/test-dotnet-http-resilience), use the guide's configuration files matching the installed version. Restrict `urlsToWatch` to an authorized sandbox URL. Follow its .NET proxy and certificate setup and first confirm a control request is intercepted. Never disable TLS validation or send production credentials.

1. Put `RetryAfterPlugin` before `GenericRandomErrorPlugin`. Configure the errors file with a dynamic Retry-After on 429 and transient server errors. Run `devproxy --config-file devproxyrc.json`, then call the sandbox from the application. Compare proxy sends, delays and final outcomes.
2. Run `devproxy --config-file devproxyrc.json --failure-rate 100` to check exhaustion and no unsafe retries. Use a separate `LatencyPlugin` configuration with min/max above the attempt timeout to distinguish attempt and total expiry.
3. Cancel during a wait and confirm there is no further send. Stop the proxy, restore test settings and repeat the healthy case. Keep this evidence separate from deterministic tests.
