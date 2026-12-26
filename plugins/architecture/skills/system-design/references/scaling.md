# What saturates first?

Trace one user operation and its asynchronous consequences. For each hop record offered versus completed work, visits, bytes, wait and service time, constrained resource, safe rate and evidence window. Use [capacity math](capacity.md). Distinguish a burst that drains from a sustained deficit. Test skew and one failure domain lost. If a ceiling is unknown, give a load-test range and stopping signal instead of a fleet size.

## Follow the evidence

These are diagnostic hypotheses, derived from scaling axes [BM27], state placement [SI1] and workload examples. Check a prediction before scaling.

| Symptom and evidence to collect | Cheapest plausible relief | Watch next |
|---|---|---|
| Tail rises while CPU is low, pool waits and lock duration rise | Shorten transactions, remove network waits under lock, index the measured predicate. Bound concurrency before enlarging pools. | Database write I/O or a single contested record |
| Worker threads queue behind blocking I/O | Reduce round trips, batch bounded work or use asynchronous I/O. Cap outstanding calls. | Connection limits, downstream quota |
| CPU saturates with parallelizable work | Remove repeated transforms, scale up if cheaper and feasible, then replicate stateless workers. Include session and drain behavior. | Shared store, bandwidth, startup delay |
| Write amplification and storage grow | Check redundant indexes, compaction, expiry and historical reads. Partition by time for pruning where appropriate. | Hot newest partition and maintenance windows |
| One tenant or key dominates | Separate workload classes, cap noisy tenants, collapse duplicate reads. Split writes only where the invariant can be partitioned. | Merge cost, ordering and skew within the large tenant |
| More workers reduce goodput | Compare successful work with retries, queue age and dependency limits. Throttle at ingress and isolate slow destinations [SI17]. | Unserved demand, fairness and drain time |
| Large responses dominate egress | Measure on-wire size, avoid retransmission, deliver immutable content near readers when access permits [SI23]. | Origin refill, purge lag and per-GB charges |

## Choose storage by the path

Write down keys, predicates, range order, joins, update rate, retention and required atomicity. Prefer the existing relational store for related writes and flexible queries when measured limits permit. Verify plans and index selectivity at realistic cardinality. An index accelerates a particular read while increasing write, space and rebuild work. Point lookup with little joining can favor a key-value model. Large immutable payloads can use blob storage with separately committed metadata [SI25]. A search index or aggregate view needs a rebuild path and freshness contract [SI22]. Do not add a store without pricing synchronization, backup and on-call.

## Change distribution deliberately

- Precompute on write for frequent reads and bounded audiences. For extreme fan-out or inactive readers, compute on read or mix strategies [SI19]. Account for invalidation and duplicate work. A live connection does not replace durable history. Reconnect from a gap-safe cursor [SI20].
- Route for locality and even work, measuring the busiest partition in operations and bytes. Hash for dispersed equality lookups, range for scans, a composite key for locality within a tenant. Consistent hashing can reduce movement when membership changes [SI10]. It cannot split a single hot key.
- Rehearse a move under live load. Reserve bandwidth and space, copy a checkpoint, replay changes including deletes, compare ranges, fence stale routes and switch ownership by generation. Verify reads and recoverability before cleanup. Follow [migration](migration.md) and [state guarantees](data.md).
