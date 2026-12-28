# Observe, troubleshoot and review

## Two levels of evidence

A retry can improve the caller's success rate while the provider gets slower. Measure both.

| Level | Signals |
|---|---|
| Logical operation | Parent activity around admission through body, decision and local recording. Duration, deadline expiries, caller cancellations, final status, degraded responses, unknown writes, unresolved age, time to reconciliation and confirmed duplicate effects. Link later recovery work to the original intent in protected state. |
| HTTP attempt | Child client activity or transport observation, attempt index, duration, status class, exception family, retry delay and trigger, timeout owner, retry exhaustion, breaker transitions, local rejections and upstream throttling. Include abandoned hedges and calls suppressed before the wire separately. |

- Start with existing `ILogger`, `ActivitySource`, `Meter` and the application's tracing exporter. Propagate trace context across trusted boundaries. Keep business keys separate from trace and attempt IDs. With multiple handlers check which logs surround the entire handler chain and which sit next to transport. A Polly execution event is not proof a packet left the process.
- Check the `System.Net.Http` meter for `http.client.request.duration`, `http.client.request.time_in_queue`, `http.client.active_requests` and `http.client.open_connections`. Measure body completion separately. Compare measured sends with provider ingress and logical calls.
- On the `Polly` meter look for `resilience.polly.strategy.events`, `resilience.polly.strategy.attempt.duration` and `resilience.polly.pipeline.duration`. Inspect `OnRetry`, `OnTimeout`, `OnCircuitOpened`, `OnCircuitHalfOpened`, `OnCircuitClosed` and `OnRateLimiterRejected` with pipeline and strategy names. Verify the host enables collection and exports a synthetic failure. The [meter listener test](examples/Tests/PipelineTests.cs) isolates one pipeline and observes a retry across two sends. Track final exhaustion at the operation boundary. A retry event records a decision, not necessarily another send.
- Keep dimensions bounded, e.g. dependency alias, operation template, status class, timeout phase and outcome. Never tag metrics with raw URLs, keys, reference IDs, customers or exception text. Check automatic client logs, scopes, query strings, headers and trace exporters for credentials, cookies, payment data and payloads. Use redacted trace correlation and access-controlled reconciliation records.
- Example — 1,000 initial sends, 120 retries and 20 final failures in a window imply 1.12 sends per initial send, and 2% logical failure if those were 1,000 distinct operations with terminal results. Reconcile missing/cancelled operations, rejected calls and hedges before interpreting ratios. Alert on rising attempts per operation, queue time, unknown count and age, exhausted budgets and persistent reopenings.

The [export drill](examples/Drills.md#inspect-exported-traces-and-metrics) checks parentage, retry decisions and synthetic leaks. Inspect the actual exported records. A redacted console renderer alone cannot show what reached a collector.

## Read-only incident triage

Pick a time window, deployment, route and unaffected comparison. Trace one slow or duplicated operation end to end using authorized records. Compare **deployed** options, package versions and traffic per instance. Preserve the original evidence. Do not replay production writes, change limits, reset breakers or inject faults without explicit authorization.

| Symptom | Discriminating evidence | Verify a correction |
|---|---|---|
| Long client latency, fast provider | Queue time rising before provider ingress suggests pool or permit contention. Fast headers with slow completion suggests stalled reads, parsing or an undisposed body. Compare both with DNS and handshake spans. | Hold a body open in a local test. Confirm disposal, independent healthy traffic and bounded queue wait. |
| Errors just after deployment or address change | Compare cold and warm connections, resolver results, handler age, actual destination and client captured by singleton. High new-connection rates suggest churn. | Rotate local destinations. Confirm new connections use the change without per-call handler creation. |
| 503 or 429 wave after small slowdown | Compare originals, downstream sends, retry spacing and quota partitions. Separate local limiter rejections from remote replies. | Simulate overload. Confirm bounded amplification and a gradual recovery without synchronized bursts. |
| Breaker never opens or blocks unrelated calls | Count eligible executions in one pipeline window, check scope, resets, predicates, attempts versus logical calls and endpoint mix. | Reproduce sparse traffic then a sustained fault. Verify unaffected endpoint and recovery probe. |
| Duplicate payments or success with no receipt | Match ledger effects to original reference, keys, payload, region, timestamps, retry layers and workflow re-entry. Distinguish duplicate logging from actual settlement. | Stop unsafe replays in the proposed fix. Run both [lost-reply tests](examples/Tests/PaymentTests.cs) and verify reconciliation. |

Give the leading explanation, evidence for it, what would disprove it, next safe check, mitigation and rollback signal. Stage authorized changes on bounded traffic. Recover deferred work at a measured rate and reconcile unknowns before reopening automated submissions.

## Review discipline

Read the diff and full registration in the host. Trace a successful reply, loss after commit, cancellation and sustained outage through the actual catches and return values. **Check exception types literally**. A catch for `HttpRequestException` does not catch `OperationCanceledException`. Distinguish missing handling of a local timeout from correctly propagated caller cancellation. Distinguish a false approval on 202 from false decline on an exception. Verify line numbers against the supplied file.

Prioritize irreversible effects and misleading success, then unbounded waits, retry multiplication, saturation, broken cancellation and composition or lifetime defects. For each finding report severity, exact location, trigger, observed behavior, business consequence, smallest fix and a failing-then-passing check. Label uncertain provider guarantees as questions. If the existing setup is adequate, say why, state what evidence would change the decision and stop.
