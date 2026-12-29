# Bound the whole path

## Choose by work and order

| Workload | Starting point | Check before increasing parallelism |
|---|---|---|
| Each operation needs the prior receipt, one mutable cursor or one exclusive resource | Sequential await | Independent preparation may overlap if the contract justifies buffering and ordered commit. |
| CPU-heavy independent range or collection | `Parallel.For` or `Parallel.ForEach` with synchronous bodies, local accumulators and a protected merge | Partition skew, scheduler, core budget, shared writes, reduction order and overflow. Iterations cannot depend on running together. A break or stop leaves already running work. |
| Pure parallel query | PLINQ, retain order with `AsOrdered` at a supported source when required | Ordering and merge buffers cost memory. Ordered output doesn't order side effects inside operators or `ForAll`. Verify ties and numeric reproducibility. |
| Independent asynchronous bodies, no ordered emission | `Parallel.ForEachAsync` (.NET 6+) with explicit positive `MaxDegreeOfParallelism` and caller token | Await each entire body and pass its supplied token to nested waits. On the default scheduler, default and −1 use a processor-count limit, often unrelated to I/O capacity. A custom scheduler can change the effective degree. Record important faults at origin if cancellation can race. |
| Different stage rates, fixed workers, independent producers | Bounded channel per handoff | Assign each edge one completion owner. Count queued items, waiting writers, active readers and any hidden prefetch separately. Older targets can use a compatible existing Channels package or fixed workers with bounded admission. |

Start from the binding limit. With 24 downstream slots, 4 reserved and 2 concurrent calls per item, budget at most 10 such items across all producers sharing that dependency. Three independent loops of 10 could issue 60 calls. Include replicas, hedges and retries that actually overlap. Reuse a shared local gate for a process budget, and divide external capacity across processes or coordinate elsewhere. A concurrency cap alone cannot enforce requests per second.

**Memory check.** Two writers each holding one pending item, 32 queued and four workers each holding one give up to 38 payloads under these assumptions. At 2 MiB each that's 76 MiB before source buffers, results and copies. Add upstream queues, waiting callers and any retained output. Bound payload sizes or budget by bytes. Reject, shed or push back before allocating expensive work. A bounded channel plus unlimited unawaited writes still grows.

**Variable sizes.** Four workers each need three units of an eight-unit budget. If each acquires two one at a time, nobody can obtain the third. Reserve the whole weight before allocation. One dispatcher can debit a byte counter, start independent work and refund on actual last use. Keep a single pending descriptor, handle completions even during a stalled pull, and reject impossible sizes. This can delay small jobs behind a large one. If a pool can return larger buffers, budget for actual retained capacity or choose bounded size classes. A canceled wait cannot release borrowed storage.

## Ordered output without unbounded retention

If item zero stalls, even eight workers can finish millions of later items. A dictionary keyed by sequence number grows without bound if a completion opens another slot. Bound **admitted but not emitted** work.

1. For finite input allowing batch latency, read up to N elements into a private batch, one `MoveNextAsync` at a time. Copy or take ownership of borrowed slices before advancing a source that reuses its buffer. Run at most N transforms, join them and emit successful results serially in input order before reading again. No global results list. Decide whether a failed batch publishes any prefix. Earlier batches may already be visible.
2. A sparse live source can stall while filling that batch. For prompt emission use a sliding window with an admission credit **before** pulling input, indexed slots and a single ordered emitter. Return credit after final emission or explicit abandonment. Ensure a stalled next read cannot prevent emitting a ready prefix. Reserve space for the earliest missing result so later completions cannot fill a queue it needs to enter.
3. A synchronous start can throw, or a later task can fail behind a stalled head. Wrap each invocation in a supervised task that records the cause and signals stop **inside its own catch**, even during startup. Pass that token into the source, peers and sink. Stop new work, await every started handle and iterator cleanup before reporting. Handle a write fault and an early exit the same way. [Ownership](ownership.md) covers competing errors.

Test with item zero held, later items ready and a counting source. Inspect the highest pulled-minus-emitted count, active peak, output order, write overlap, final disposal and failure of a later item while zero waits. Memory bounds require both the test and a bound on what each slot retains.

## Channel semantics

| Full mode | Consequence when full |
|---|---|
| `Wait` | Await `WriteAsync(item, token)` for backpressure. `TryWrite` can fail immediately on fullness or closure. Define rejection. |
| `DropWrite` | Lose the arriving item. A successful write can still mean a drop. |
| `DropOldest` / `DropNewest` | Evict the oldest / newest **buffered** item to admit the arrival. |

Use loss only when permitted. Count and release dropped resources via a safe dropped-item callback where available. Unbounded channels fit only when another bound or an explicit growth policy justifies them. `SingleWriter` and `SingleReader` are promises about actual concurrency. Include shutdown paths. Leave synchronous continuations disabled unless inline execution is safe.

`WaitToWriteAsync` and `WaitToReadAsync` indicate opportunity. A rival can win before `TryWrite` or `TryRead`, so loop or use the combined operations. `ReadAsync` reads one or signals closure. Preserve fault information. `ReadAllAsync` handles normal exhaustion. Completion of a write signifies neither completed processing nor durability. Multiple readers compete for items, with no guarantee of processing order.

### Supervise both directions

**Failure sequence.** A reader takes 0 and suspends. A writer fills the slot with 1 and waits to write 2. The reader throws. A coordinator awaiting both never reaches the catch that would release the writer.

- Start cooperating sides without first awaiting a fill or drain. On success let one coordinator `TryComplete()` after **all** producers finish. Individual producers closing in their own finally can cut off their siblings. Drain readers and join their work. A stage with several workers owns its output until all finish.
- On failure record the initiating exception, wake blocked operations immediately and close affected writers through the designated owner. Use a shared cancellation path through pending reads, writes, source enumeration and processing. Supervise the first unexpected exit in either direction. A producer fault must reach readers. A consumer fault, cancellation or intentional early stop must reach producers. Forward-only completion cannot unblock upstream. A later `TryComplete(error)` can lose to success, so preserve independent stage failures.
- Decide drain versus abandonment. On abort, prevent further effects as the contract requires. Stop competing users, account for leftover payloads and observe terminal errors. Waiting for `Reader.Completion` with unread items and no reader can hang. Even a drained channel may have handlers still running. Join them separately. See [L10–L13 and L17](../examples/Pipelines.cs).

## Async streams

A pull sequence need not be replayable or bounded internally. Pass `WithCancellation(token)` at enumeration. In a C# async iterator use `[EnumeratorCancellation] CancellationToken token = default` and actually check it or pass it to waiting APIs. Avoid simultaneous moves or disposal racing an outstanding move. `await foreach` performs asynchronous cleanup where supported, including on break and exceptions. For manual enumeration use `await using` on the enumerator. Audit cleanup faults and separately owned producers. Ending enumeration alone need not stop them.

**Cleanup can be the blocked join.** An outer catch around `await foreach` runs after enumerator disposal. Suppose the sink faults, the iterator enters its finally and joins a producer waiting on a full channel. The outer catch that should cancel the producer never runs. Signal upstream inside the loop body before breaking or rethrowing if cleanup depends on that signal. An iterator owning a producer should stop it before joining in its own finally, including on early exit. Retain both the original and disposal failures. [L18](../examples/Pipelines.cs) forces this dependency.

A ready channel item can still be yielded after cancellation. If shutdown forbids starting another job, coordinate the claim-to-start transition with the shutdown fence and explicitly settle a claimed-but-skipped item. A polling check reduces work but cannot make the transition atomic.
