# Does the workload fit?

Use the actual operation mix and retention [SI6]. Mark each input as measured (where and when), supplied or assumed. Vary the uncertain input that could reverse the decision. Show the formula, substitution, units and consequence. Check arithmetic. Decimal MB = 10⁶ B, MiB = 2²⁰ B. Convert bytes to bits before comparing with bit rates.

## Find the first limit

These estimates extend the book methods. Use only the relevant rows.

| Quantity | Estimate and check |
|---|---|
| Demand | Daily active user count × mean operations per active user that day ÷ 86,400 seconds gives mean operations/s. For peak use busiest count ÷ interval or an explicit peak factor. Split by operation. |
| Downstream work | Sum arrival rate × visits × mean attempts per class. Include polling and background work. Retries multiply across layers. Recalculate under failure. |
| Concurrency | In steady state, mean in flight ≈ completions/s × mean elapsed seconds. For pools use connection hold time. Separate idle sockets from busy requests. |
| Latency | Per request add serial waits, queueing and the slowest required parallel branch. Measure end-to-end tails including failures. Adding component p99s cannot establish the total p99. |
| Bandwidth | Sum operations/s × wire bytes per operation per direction and link. Include copies, replication and overhead. Price only billable crossings [SI24]. |
| Storage | Items/s × stored bytes/item × retention seconds. Account for updates, indexes, tombstones, replicas, backups and rebuild space. Count each copy once. |
| Fleet | Round up peak work/s ÷ usable work/s per unit at target latency. Apply headroom once. Verify enough survivors after the required failure. |
| Shards | Take the largest rounded-up ratio of demand to per-shard capacity across storage, reads and writes [SI5]. Test hot keys and rebalancing. |

Confirm the bound with a representative mix through saturation and recovery. Check [what limits growth next](scaling.md).

## Recovery and cost

**Backlog.** At 90 jobs/s a four-minute stop queues 90 × 240 = 21,600 jobs. At 120 successful completions/s with arrivals continuing, drain time = 21,600 ÷ (120 − 90) = 720 s. Clearing the queue within ten minutes after restart needs at least 90 + 21,600/600 = 126/s. At 90/s or less the queue never clears. Use the slowest stage. For variable load, carry forward max(0, backlog + arrivals − completions) per interval. Check the last point at which remaining capacity can still cover outstanding work plus new arrivals.

**Cache.** Origin reads/s = eligible reads/s × miss fraction + bypass + refresh. With no extras, 6,000/s at 95% hits gives 300/s. At 90% hits that becomes 600/s. A 450/s limit needs at least 1 − 450/6,000 = 92.5% hits before margin. Test cold refill and cap origin load.

**Cost.** Compare feasible plans for the same service period and recovery target. Include fixed commitments, billed unit-hours and rounding, storage, requests, transfer, standby, migration overlap and operator time. Compare total and per-success cost. If spend ties, compare recovery margin. Use a break-even range when prices are missing. Verify billed units and completed work in the same trial.
