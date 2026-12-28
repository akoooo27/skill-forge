# Contain a slow or failing dependency

A slow response holds a connection or stream, memory and a waiting operation. Other callers queue, time out and retry, passing the failure upstream. Losing an instance can move this load to its peers. Async I/O releases a thread during waits but leaves those other costs. Break the specific path that transmits the failure.

## Pick the resource to bound

| Control | Unit | What still needs protection |
|---|---|---|
| Concurrency limiter or bulkhead | In-flight operations or attempts | Fast calls can still exceed requests/s. A bulkhead reserves separate capacity so a failing provider cannot starve unrelated work. |
| Token bucket or window rate limit | Starts per interval and allowed burst | A slow server can still accumulate excessive in-flight work. Count retries and hedges against the provider quota. |
| Transport pool | Connections per target | Multiplexing, downstream quotas, active bodies and waiting tasks. |
| Admission and bounded queue | Work waiting for a permit | Bound wait **and** length. Shed early when the caller cannot wait. Unlimited queuing turns overload into timeouts. |

At steady 60 calls/s, mean occupied time increasing from 100 ms to 2 s changes average in-flight demand from 6 to 120. A 12-permit partition at 2 s can sustain about 6/s. Reject or defer excess work and preserve unrelated capacity. Size by measured service time, burst behavior, memory per response, provider limits and replica count. Ten replicas with 12 permits each can still present 120 requests. Reserve headroom for probes, critical operations and recovery. A zero queue is reasonable for work that will be useless late. Track rejections separately from remote 429s. Holding a permit through a long backoff is also a cost.

The [ratings example](examples/Clients/Registration.cs) limits through headers. If bodies accumulate, use a shared gate with zero or bounded waiting. Start one caller-linked deadline before admission. Pass it through send, read, destination write and flush. Release only after disposal, even on cancellation. See the [download implementation](examples/Clients/Downloads.cs) and [load exercise](examples/Drills.md#load-a-slow-dependency). Verify a healthy route still serves under saturation. Avoid a CPU-heavy fallback that just moves the bottleneck.

## Is a breaker worth its state?

- **Closed** admits calls. Within a sampling duration, a handled failure ratio at or above the threshold can trip once minimum throughput is reached. Count executions at the breaker's actual position. A business rejection, caller cancellation or one account's quota is often a poor signal for global health.
- **Open** rejects locally, typically via `BrokenCircuitException`. Avoid immediate retries of this rejection. Return the agreed degraded or unavailable result. The break duration gives the dependency breathing room.
- **Half-open** allows a trial after the break when work arrives. A successful trial closes the circuit. A handled failure reopens it. This is a real operation. Never invent a test charge. Measure reopen frequency, suppressed requests and the surge after recovery. Do not rely on a timer to prove health.
- Reuse pipeline state per meaningful failure domain in a process. A new breaker per request learns nothing. Sharing across independent endpoints can turn a partial failure into an outage. Avoid unbounded keys such as user IDs or raw paths. Consider per-authority or a finite set of operation classes. Factor in per-instance traffic, handler or configuration churn and autoscaling.

Example sizing — at 20 attempts/s per process, a 10 s window usually sees 200 executions. A minimum of 50 with a 50% failure threshold can open at 25 failures among the first 50 after a fresh start. In a full 200-sample window that threshold takes 100. Compare with ordinary error bursts and how long callers can endure degradation. Select the break interval from likely recovery time and acceptable probe load. A dependency called twice per minute cannot normally reach 100 samples in 30 s. A single deadline and fail-fast admission may be enough. Tiny samples cause oscillation. Validate a sustained outage, sparse traffic and failed as well as successful probes.

## Degrade honestly

| Capability | Acceptable only with business approval | Guardrail |
|---|---|---|
| Catalog descriptions, ratings | Serve bounded stale data or omit the optional widget | Preserve tenant and authorization boundaries, disclose age and missing fields, bound refresh fan-out. |
| Price, availability or inventory hold | Mark unavailable, or display an indicative value | Revalidate before commitment. Never confirm a reservation from a stale read. |
| Payment, refund, order submission | Return a known rejection, unavailable before dispatch, or pending confirmation after an ambiguous send | No synthetic approval or fulfillment. Defer only with durable acceptance, a named recovery owner, stable identity and a status path. |
| Extended outage | Reduce features, shed low-priority work and stage recovery | Avoid draining all deferred work at once. Watch backlog age and confirmed effects. |

## Hedging is speculative duplicate execution

Consider it only for a measured tail on latency-critical, cheap, replayable reads when spare capacity and independent replicas exist. Choose a delay from the distribution. At 1,000 reads/s a hedge at p95 might add about 50 sends/s from slowness alone, approaching 1,000 extra if all slow down. Count immediate failures too. Set an extra-attempt cap, overall deadline, per-endpoint capacity and quota. Ensure equivalent auth, consistency, locality and data residency. Cancellation of losers cannot undo work. Check cleanup and duplicate load at the provider.

`AddStandardHedgingHandler()` replaces the standard retry handler. Order is total timeout → hedging → per-endpoint limiter → per-endpoint breaker → per-endpoint attempt timeout. Default routing can reuse the same URL and authority (scheme, host, port). Use explicit trusted routes for alternatives. The pinned package has 30 s total, 2 s delay and **one extra** hedge by default. Its endpoint limits match the [standard defaults](dotnet.md). See [the measured distinction](source-map.md#library-behavior). Never assume ten requests, independent capacity, method exclusions or a separate replica. Avoid hedging writes, expensive queries, streams, quota-bound APIs and correlated outages.
