# Resilience and recovery

## Decide what survives

For each critical operation, mark the durable acknowledgment, invariant, caller deadline, and dependency that can prevent completion. Decide what the caller sees during timeout, saturation, partition, or data loss. An optional preview can disappear. A read can use a snapshot within an agreed freshness bound. A mutation that allocates a scarce resource requires provable write authority even during a partition. Define what happens when freshness or authority is unknown. [BM25] [BM26]

## Production extensions for request and queue failure

- **Bound the wait.** Start with an end-to-end deadline and reserve time to return the result. Pass the remaining budget and cancellation to downstream work. Set each attempt’s timeout within that budget. A timed-out mutation may have committed. Look up the outcome using the same operation identity before making a fresh attempt. See [state and consistency](data.md).
- **Retry at one layer.** Classify retryable failures, cap attempts and elapsed time, apply exponential backoff with jitter, and honor retry guidance within the deadline. Set a retry budget per dependency, such as a capped fraction of original requests. When depleted, fail or degrade. Isolate dependency pools and bound in-flight calls. If a breaker helps, define its trip signal, bounded recovery probes, and fallback. [BM25]
- **Protect scarce capacity.** Cap in-flight work and queue length before saturation. Shed optional work first and reserve capacity for critical operations. Push back by pausing intake or slowing producers. Use a token bucket when callers can burst within a sustained rate. Pace admissions when the dependency needs a steadier flow and requests can tolerate waiting. [SI8] Use per-tenant quotas to contain noisy neighbors. Where a quota spans replicas, make admission atomic at that scope or allocate bounded local shares. Define behavior when quota state is unavailable. For HTTP, distinguish a caller exceeding quota (`429`, with retry guidance where available) from service overload (`503`). [SI9]
- **Keep accepted work recoverable.** Watch oldest pending age against the completion promise. Bound retries and isolate poison items with the failure reason and an owner. During replay, check that the item is still authorized and within the safe replay horizon. Start from an explicit checkpoint, cap replay throughput alongside live traffic, and reconcile business outcomes before closing the incident. Pause if age or live error rates breach the agreed limit. See [capacity and drain estimates](capacity.md).

## Production extensions for failover and restore

Set a recovery time objective (RTO) for each scenario from disruption to usable service, including detection and verification. Set a recovery point objective (RPO) for tolerable data loss. Measure the age of the latest usable recovery point at disruption and verify which acknowledged changes survived.

| Failure | Recovery decision and evidence |
| --- | --- |
| Zone loss | Use zonal redundancy when surviving zones can maintain authority and carry peak critical traffic. Exercise routing, storage quorum, and recovery with a zone gone. Check for shared dependencies that also fail. |
| Region loss | Compare regional standby and active regions against the recovery and latency requirements. Check replication lag before promotion, fence the old writer, verify steering delays and surviving quotas, and define how to reconcile and fail back. [SI3] |
| Logical corruption or deletion | Stop the bad writes and identify the last clean point. Replicas can carry the same damage. Restore an independently protected backup or point-in-time copy into isolation, verify invariants and access boundaries, and reconcile valid changes before returning traffic. |

## Synthesis for a recovery drill

Name the caller-visible pass criteria, incident owner, scope, and abort switch. Exercise the highest-impact gaps first using incident evidence and the likelihood of recurrence. [FA20] Slow a dependency under load and lose a commit reply. Measure critical success and latency, attempts used, and duplicate effects. Stop consumers, restart with live arrivals, and measure maximum age and observed drain time. For the selected failover and corruption scenarios, measure actual RTO and RPO, validate representative reads and writes, and record any manual dependency. Start in isolation and use bounded production exercises where the topology or traffic is essential to proving the outcome. Record who closes each recovery gap and repeat the failed drill. [BM21] [BM26]
