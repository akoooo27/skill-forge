# Deadlines, retries and backoff

## Set the outer bound first

Use the caller's deadline from ingress, including time already spent. Allocate one owner for each narrower bound. On a serial path subtract earlier work and reserve time for later steps. Parallel branches share elapsed time but their demand adds. Propagate remaining time only through an agreed protocol. A relative budget can omit transit or queueing, and absolute timestamps need bounded clock skew. A cancelled token does not travel over HTTP by itself.

| Boundary | What to check |
|---|---|
| End-to-end operation | Start a deadline before admission. Link the caller or shutdown token. Pass it through queue waits, sends, delays, reads, deserialization and local work. Use monotonic elapsed time for remaining budgets. |
| Client call | `HttpClient.Timeout` covers the invoked client operation, including default response buffering. With `ResponseHeadersRead` it ends at headers. A shorter caller token can win. Inspect effective client settings after all registrations. |
| Total resilience timeout | Wraps all inner strategies including retry delays. In the standard handler it excludes outer admission and normal caller-side body processing. |
| Attempt timeout | Bounds a single inner send. Pool wait and new connection setup can use it up. It need not cover subsequent content reads. |
| Connection establishment | `SocketsHttpHandler.ConnectTimeout` limits new connection establishment. Check DNS, proxy and TLS timings on the target runtime. A warm pooled send can bypass this path. |
| Body | Keep the remaining linked token alive. Pass it into each read, copy and parse, bound bytes, dispose the response. An idle timeout can detect stalls but a trickle defeats it without a total deadline. |

When the caller cancels, propagate cancellation even during backoff. Check the caller token first, then your own deadline source, then the pipeline event and strategy name. Polly timeout expiry can surface as `TimeoutRejectedException`. Client or token cancellation can surface as `OperationCanceledException` or its subtype `TaskCanceledException`. If multiple clocks fire, record uncertainty. Cancellation is cooperative. Using `WaitAsync` on a task can stop the wait while the send continues. Pass the linked token into the operation itself and observe cancellation at the transport. Using the original token inside a Polly callback bypasses the strategy token. Test cleanup time and work that ignores cancellation. Never infer remote rollback.

## Test the arithmetic

For sequential attempts, plan for admission + sum of attempt caps + sum of maximum waits + body and local overhead. Include backoff jitter, connection setup if outside those caps, fallback and cleanup. Never count a nested cap twice. An outer cap can cut a plan short. That limits waiting without guaranteeing all attempts can run.

- **Catalog, 1,000 ms remaining.** 50 ms for admission and setup, two sends at 350 ms, one jittered delay capped at 100 ms and 100 ms for body and local work total 950 ms. A handler cap of 850 ms bounds the two sends plus delay with 50 ms slack. A third full attempt cannot fit. The [example](examples/Clients/Registration.cs) declines responses with server-directed waits on this path.
- **Internal stock check, 400 ms caller.** 70 ms already spent, 80 ms reserved for the reply, 250 ms left. Two 150 ms attempts plus 40 ms delay would take 340 ms before parsing. Use one [linked 250 ms deadline](examples/Clients/Reads.cs) through the body. If an earlier caller deadline fires, stop sooner.
- **Unmodified standard handler.** Four potential 10 s sends require 40 s even without delays, against a 30 s total. Three retries are a ceiling. Treating 2, 4, 8 s as guaranteed waits ignores jitter and server hints.

Start with latency distributions by operation and payload under realistic load. For a tolerable 0.1% false timeout rate, evaluate p99.9 of successful calls, including cold connections and cross-region transit. Account for censored timeouts, tight distributions, deployment spikes and downstream targets. If the tail exceeds the business budget, reduce work or change the service expectation. Validate against observed timeout rate and saturation before tuning.

## Control additional load

1. Trace workflow redelivery, manual loops, SDK defaults, global client registrations, delegating handlers, proxy or service mesh, gateway and transport behavior. Count retries **plus the initial attempt**. Three client retries inside four job retries can cause (3 + 1) × (4 + 1) = 20 sends per intent. Five layers at three attempts each can reach 243. Compare traces with provider counts.
2. Pick one owner with visibility into safety, remaining time and capacity. Use an immediate retry only for a demonstrated short-lived failure with headroom. A bounded delay with exponential backoff and jitter spreads recovery. A useful local model is a random wait between zero and min(cap, base × 2^retryIndex), starting at index zero. Polly's exponential jitter uses its own distribution. Bound attempts and time separately.
3. Protect aggregate traffic. If 1,000 original requests/s leave room for only 50 extra sends/s, a per-call limit of one retry still allows 1,000 extra. Budget retries across callers, e.g. a token bucket refilled at 50/s with an explicit burst allowance, partitioned across replicas. When depleted, return the last outcome. Ensure restart, autoscaling and hedges cannot reset the fleet budget unnoticed. See [version caveats](dotnet.md).
4. On exhaustion, return the last meaningful error, degraded result or unknown outcome. Record attempts and why they stopped. Deferred work is a new scheduling decision with its own owner, expiry, identity and reconciliation rules. Never restart an ambiguous write just because an interactive deadline expired.

## Enforce an aggregate allowance

If a provider accepts 30 additional sends/s across six fixed replicas, a local allowance of five/s each uses the full steady-state margin. A bucket of three per replica also admits an initial burst of 18. Refilling one every 200 ms is a rate over time, not a strict rolling-second ceiling. An eighth replica would raise that rate to 40/s. Include deployments and restarts in capacity planning. Divide by the maximum simultaneous instances or coordinate centrally if the provider requires a hard fleet limit. Limit originals separately if they can saturate the service.

Check the provider's accounting window. A fixed allowance of 30 per second can admit 60 across a second boundary. For a strict rolling ceiling use a coordinated sliding window or paced dispatch with bounded burst at the last send boundary. A permit granted before backoff limits decisions but cannot guarantee spacing of wire sends. If using local partitions, budget for both old and new replicas during deployment and avoid refilling a bucket on restart. For centralized admission use one trusted clock, an atomic grant, a short wait inside the deadline and a clear failure policy. In the [fleet exercise](examples/Drills.md#share-a-retry-allowance), loss of the coordinator suppresses extras while separately admitted originals still run.

The [quote client](examples/Clients/QuoteBudget.cs) registers one keyed singleton bucket per process. Acquire only for the first eligible 503 on GET, before backoff. A denied lease returns the original response with no retry queue. Cancellation during backoff spends the decision conservatively. Use an outer caller deadline through body consumption. Never reuse this side-effecting predicate for a circuit breaker. Test [concurrent depletion and refill](examples/Tests/BudgetTests.cs), and compare decisions, suppressed retries and actual sends in production.

## Retry-After

Parse `response.Headers.RetryAfter`. Use `Delta` for nonnegative delay-seconds, or subtract current UTC from `Date` and account for skew. A past date provides no positive minimum. Use local paced backoff if appropriate. On missing, malformed or implausible hints use a documented conservative policy, such as returning throttled. Never convert a huge delay into an early retry through overflow or a local cap.

For an eligible request, treat the advertised wait as a floor. Add only permitted nonnegative spread. Compare it with **remaining time minus a useful attempt and reply reserve**. If it exceeds that allowance, surface throttling or schedule authorized work no earlier than allowed. Recheck after waking. With 2 s left and a 10 s hint, send nothing more. Do not clip to 2 s. [PollAsync](examples/Clients/Reads.cs) implements this for HEAD without another retry handler.

The HTTP-specific retry strategy can generate a delay from the header. Polly's `MaxDelay` bounds its own calculated backoff, **not a positive delay returned by a custom generator**. Returning null from a generator falls back to local delay. Decline the retry in the predicate or outside the handler when the hint cannot fit.
