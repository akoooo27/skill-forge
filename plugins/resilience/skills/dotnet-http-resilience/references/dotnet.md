# Match the implementation to the application

## Inspect before editing

- Check local instructions, `global.json`, project and imported props, target frameworks, lock files and resolved versions. Use `dotnet --info` and `dotnet list <project> package --include-transitive` where available. Look at the executable host, environment overrides and tests. Match its package family. The [example project](examples/Clients/Clients.csproj) pins Microsoft.Extensions.Http.Resilience 11.1.0 on net11.0 and resolves Microsoft.Extensions.Resilience 11.1.0 and Polly.Core 8.7.0.
- Search for `ConfigureHttpClientDefaults`, `AddHttpClient`, typed clients, repeated registrations using the same name, `ConfigurePrimaryHttpMessageHandler`, `AddHttpMessageHandler`, `Add*ResilienceHandler`, `AddPolicyHandler`, SDK constructors, workflow retries and manual loops. Inspect actual client resolution and execution order. A logging, signing or token-refresh handler outside retry may run once, while an inner handler runs per send.
- Use dedicated named or typed clients when the **operations** have different guarantees, even at one authority. Keep names bounded. A client supplied to an SDK matters only if the SDK uses it. Test the real composition root. Never install multiple independent resilience handlers for the same path. For a host with blanket defaults and only catalog and charges clients, move `AddStandardResilienceHandler()` from the global registration onto the catalog registration. Keep charges single-send with its own deadline. Inventory other clients before narrowing defaults. Preserve host-provided authentication, signing and tracing handlers. Clearing the whole handler collection can silently bypass them. **On 11.1.0, `RemoveAllResilienceHandlers()` triggers EXTEXP0001** even though Microsoft Learn illustrates it. Prefer stable scoped registration. No HTTP extension removes retries inside an SDK or mesh.

For Aspire, inspect the referenced ServiceDefaults project as well as the executable host. Preserve discovery and signing while narrowing retry ownership. The [host exercise](examples/Drills.md#inspect-a-running-aspnet-core-host) checks the resolved destination, stacked timeouts and cancellation.

## Choose a path

| Evidence | Smallest useful change |
|---|---|
| Existing limits and recovery meet measured needs | Keep them. Add a missing regression check only if useful. |
| Unprotected payment, one-shot upload or strict latency | Single send with caller-linked deadline. Remove hidden replay. [Payment](examples/Clients/Payments.cs) and [stock](examples/Clients/Reads.cs) need no retry handler. |
| Stable, similar operations with adequate traffic and capacity | Consider `AddStandardResilienceHandler` with explicit limits, predicates and method guards. Check the entire table below. |
| Narrow transient signal or admission alone | `AddResilienceHandler("lookup", ...)` composes just the required strategies. See [Registration.cs](examples/Clients/Registration.cs). |
| Need to wrap body validation or reconstruct each request | Use one application-owned loop or Polly v8 pipeline around the complete delegate with a fresh message and its inner token. Keep the underlying client free of duplicate retries. See [PollAsync](examples/Clients/Reads.cs). |
| Replica-safe, measured tail problem | Evaluate [hedging](containment.md) separately. |

## Standard handler on the pinned stack

Outer to inner, verified against [Microsoft Learn, source and tests](source-map.md#library-behavior).

| Strategy | Defaults | Consequence |
|---|---|---|
| Concurrency limiter | 1,000 permits, queue 0 | Holds a permit across retries and sleeps. Queueing if enabled is outside the total handler timer. No requests-per-second guarantee. |
| Total timeout | 30 s | Bounds the inner sequence. Caller still owns admission, body and follow-up. |
| Retry | 3 retries, exponential, 2 s base, jitter on, no MaxDelay, Retry-After enabled | Up to four sends, **all methods**. A server delay can supersede calculated backoff. |
| Circuit breaker | 10% handled failures, at least 100 executions in 30 s, break 5 s | Samples individual attempts. An open circuit can stop a planned retry. |
| Attempt timeout | 10 s | One inner execution. Attempts and waits can exhaust the total early. |

Standard retry and breaker classify 408, 429, status codes at least 500, `HttpRequestException` and Polly `TimeoutRejectedException` as transient. The token-aware predicate also detects a particular connection timeout shape (uncancelled context, core library cancellation exception wrapping a timeout). Do not classify all cancellation this way. A bad certificate or permanent 501 can match a broad predicate. Check the actual failure type and adjust breaker and retry classification **separately**. Generic Polly retry handles exceptions other than cancellation by default and has no HTTP status policy.

The standard and standard hedging registrations set `HttpClient.Timeout` to infinite in this version. Later configuration can override it. A plain client starts at 100 s. A custom resilience handler does not automatically give you the standard timeouts. Use an explicit [outer bound](budgets.md) even when disabling a competing client timer.

## Configure without reopening unsafe paths

- `options.Retry.DisableForUnsafeHttpMethods()` excludes POST, PATCH, PUT, DELETE and CONNECT, including idempotent-but-unsafe PUT and DELETE. `DisableFor(HttpMethod.Post)` excludes just the specified method. These helpers wrap the current predicate, so apply them **after** assigning `ShouldHandle`. They need a request from the response or resilience context. They do not establish safety for unexpected methods, streaming bodies, misused GETs or hedges. Prefer an explicit allowlist that fails closed for missing context, as in the catalog. Test exceptions as well as responses.
- `HttpRetryStrategyOptions` understands Retry-After. Replacing its delay generator can discard that behavior. Return false from `ShouldHandle` to decline a retry. Handle the final HTTP result even after exhaustion. A returned 503 is not automatically thrown. Treat a Polly timeout inside versus outside retry as different events.
- The first strategy added on a builder wraps the next. Limiter outside retry bounds concurrent logical operations, inside it bounds active sends. Breaker outside sees final outcomes and can miss failed attempts. Timeout outside limits the sequence, inside limits each send. In the [custom pipeline](examples/Clients/Registration.cs) the caller token bounds the remaining application work.
- Bind one named section with the standard handler configuration overload or bind a typed snapshot and validate at startup. The example reads `Catalog:AttemptMs` and `Catalog:TotalMs`, rejects impossible sums and uses one immutable set of limits. Validate positivity, upper bounds, breaker window versus attempt timeout, throughput and queue wait. Zero retries means omitting retry or excluding the operation, not blindly assigning zero to a positive-only option. Test startup and effective values after any reload. Rebuilding pipelines may reset state.
- Version trap on 11.1.0 — the package describes `RetryBudget`, `UseBudgetedRetries()` and `AddRetryWithBudget`. Setting `HttpRetryStrategyOptions.RetryBudget` triggered experimental diagnostic **EXTEXP0001** in the SDK 11 build. It is opt-in. Do not assume a fleet budget, suppress diagnostics or copy these APIs into earlier releases. Evaluate the target package's support or use existing [aggregate admission controls](budgets.md).

## Trace SDK and configuration boundaries

For a [Blob metadata read](examples/Drills.md#trace-a-real-sdk), inspect both `BlobClientOptions.Retry` and the exact transport injected into the SDK. A separate named client cannot affect a default SDK transport. Decide whether SDK-specific classifications, secondary endpoints and retry hints make the SDK the better owner. If so, supply a transport with no competing retries. If the HTTP client owns them, disable SDK retries explicitly and verify the call count at the innermost handler. Restrict the client to the operation tested.

For dynamic changes bind one options name and use `context.EnableReloads<TOptions>()` with that same name. Validate before replacing the pipeline. Keep retry allowances that must survive reload outside the builder. A new breaker can start closed even if the prior one was deliberately isolated. Put an operator stop outside the rebuilt pipeline or keep admission closed until the new instance is verified. Treat admitted work as live until completion. Record requested and applied revisions separately, alert on failed or stopped reloads, and rehearse restoring the last valid configuration. Polly documents that a failed reload retains the previous pipeline and stops dynamic reloading. Verify recovery before relying on a subsequent edit. See the [live probe](examples/Drills.md#reload-a-live-pipeline).

## Beyond HTTP and legacy code

`Microsoft.Extensions.Http.Resilience` supplies the HTTP integration. `Microsoft.Extensions.Resilience` builds on Polly and supplies resilience telemetry enrichment. For a distinct delegate boundary, Polly v8 supports DI registration via `AddResiliencePipeline`, reused pipelines and `ExecuteAsync`. The [delegate example](examples/Tests/PipelineTests.cs) wraps one read and records the retry with a meter listener. Work inside must use the supplied token. Wrapping the same HTTP call twice multiplies sends.

For legacy `Microsoft.Extensions.Http.Polly`, inventory `IAsyncPolicy<HttpResponseMessage>`, `PolicyWrap`, predicates, waits, timeouts, fallback, breaker scope and policy selectors. Capture sent counts, delays, bodies, cancellation and effects before migrating. Translate one client to a v8 pipeline, in nesting order, replacing the old handler in the same change. A consecutive-failure breaker is not equivalent to a sampled ratio. Compare traces and failure tests under identical load and retain a rollback path. A compatible, adequate legacy client need not be migrated during incident triage.

## Package compatibility

Check the resolved package as well as the target framework. A framework alone cannot determine whether a helper exists. The [compatibility drill](examples/Drills.md#verify-a-package-upgrade) compares these exact combinations.

| Runtime | Microsoft.Extensions.Http.Resilience | Polly.Core | Relevant observations |
|---|---|---|---|
| 8.0.34 | 8.10.0 | 8.4.2 | No `DisableForUnsafeHttpMethods` helper in this package. Use a strict predicate or separate clients. .NET 8 is out of support. |
| 10.0.16 | 10.11.1 | 8.4.2 | The method guard compiles. No `HttpRetryStrategyOptions.RetryBudget` property. |
| 11.0.1 | 11.1.0 | 8.7.0 | The guard compiles. The budget property exists but its direct use triggers EXTEXP0001. |

All three unmodified standard registrations sent an inert POST four times on 503. Both narrowed variants sent one POST and two GET attempts under the scripted failure. The custom handler kept the 100 s client timeout and the standard handler set it to infinite. These observations cover the probe, not every API in the .NET 11 lab. Rebuild and measure after package changes.
