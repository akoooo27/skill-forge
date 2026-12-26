# Where is the decision final?

Give each contested transition one authority [BM4]. State what must hold at commit, what acknowledgment promises and what readers may see afterward. These production checks extend the book concepts.

## Race two requests

- **Same or different?** Compare a retransmission with a new event reusing the same fields. A receipt ID only protects retries after assignment. For counters that reset or wrap, verify the source and generation. If identity is unknowable, preserve the evidence and choose a safe fallback.
- **Can both win?** Enforce one claim with a unique constraint. Reserve stock by conditionally decrementing available units and checking affected rows in the reservation transaction. A separate check can race. For rules spanning rows, use a shared guard, suitable constraint or serializable transaction. Retry the whole decision after conflict. Bound waits on hot records and measure retry latency.
- **Must effects appear together?** Reconsider the split first [FA17]. Coordinated commit requires participant support and recovery and cannot cover arbitrary external effects. Where intermediate states are acceptable, persist saga progress, reservation expiry and compensation [BM15]. A refund leaves a charge in history. Assign an owner for failed repairs.

## Follow the effect across a crash

Check each handoff [FA14b] [BM25]. A broker guarantee ends at its boundary.

| Gap | Recovery |
|---|---|
| Lost reply | Bind the key to tenant, authorized actor, operation and intent. Claim it atomically with the mutation and result. Reject changed intent. Recheck access before returning pending status or a prior result. |
| Committed but unpublished | Write an outbox entry in the business transaction. Relay with retries and durable checkpoints. Monitor oldest pending age. If the broker accepts a send but confirmation is lost, retry can publish twice. |
| Duplicate delivery | Record the event ID uniquely per consumer in the same transaction as its local effect, then acknowledge. Keep that evidence through replay and restore or quarantine older work. |
| Out-of-order updates | Order per entity at the authority. Ignore obsolete snapshots. Pause deltas on gaps and replay or rebuild. Sortable IDs alone cannot prove commit order [SI14]. |
| Unknown external result | Persist intent and a stable provider key per action. Query or reconcile before retrying within its guarantee. If certainty or retry protection is missing, protect the resource and escalate. A local sent flag leaves a crash gap [SI18]. |

Apply a result only to the matching owner, attempt and allowed state. A stale failure must never undo a newer success. Resolve reservations on definitive rejection and notify the caller. Test crashes on both sides of the handoff.

## What can a reader trust?

- **Freshness.** Use an authority with the required read semantics. For read-your-writes, return the committed version and wait within budget for at least that version or use the authority. Specify maximum projection age and a fallback.
- **Failover.** State which failures an acknowledged write survives. Verify replica persistence, promotion and fencing. During partitions, serialize conflicting writes through the valid authority or refuse them. Preallocated rights may allow bounded local work. Convergence needs delivery and a conflict rule. Last-write-wins may discard valid changes.
- **Replica overlap [SI11].** For a fixed set of N replicas, reads from R distinct replicas and writes acknowledged by W distinct replicas, R + W > N ensures overlap. Linearizability also depends on the protocols, concurrent writes, failures and membership changes.
- **Caches [BM28] [SI2].** Scope keys by tenant, access, parameters and version. Budget replica lag and all cache layers. Invalidate after commit. Delayed replication can allow conflicting updates [FA15]. Guard late fills by version or use immutable generations with a controlled pointer. Expiry alone cannot bound staleness. Reauthorize sensitive reads or fail closed. Test invalidation loss and [cold load](capacity.md).
