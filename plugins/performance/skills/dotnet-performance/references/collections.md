# Count traversals, keys and outputs

Use [W6, W9 and M1](books.md) for the cost model and [C, R9–R11](source-map.md) for current APIs and their limits. These examples assume in-process data. For a provider query, [check the boundary](io.md) first.

## Pick one representation for the dominant operation

| Need | Start here | When to change |
|---|---|---|
| Fixed sequence, indexed or sequential access | Array. Contiguous slots help locality. An array of references still points elsewhere for the payload. | Use a list for growth. Appends are amortized O(1), but growth can allocate and copy O(n) at once. Reserve a credible count or bounded estimate. Avoid sizing from unchecked input or counting a stream just to reserve space. |
| FIFO, LIFO or next priority | Queue, stack or priority queue (in-box from .NET 6). Removing index zero repeatedly shifts the rest of a list. | A heap supports O(log n) enqueue/dequeue. Include a sequence in the priority if equal priorities must be stable. A final full ordering may be simpler for one batch. |
| Existence or value by key | HashSet for membership, Dictionary for a value. Expected constant probes with good hashing, plus key hashing/comparison cost. | For a few items scanned once the index build and extra storage can cost more than the scan. A sorted array plus binary search fits infrequent updates and many ordered probes. Count sorting and insertion costs. |
| Read-many snapshot | A private dictionary with no subsequent mutation and safe publication. | Frozen collections (.NET 8+) trade construction for read throughput. Measure build time, retained size and lookups between rebuilds. Immutable collections support persistent versions with shared structure. A read-only wrapper can still reflect writes. |
| Shared updates | Keep state local or lock one short invariant. Use concurrent collections for supported independent operations. | Separate thread-safe calls do not make a transaction. A GetOrAdd factory can run several times outside internal locks. Avoid side effects or use explicit coordination with failure and eviction rules. |

Compare total work over the index lifetime. For n rates and m orders, scanning per order can examine n × m entries even when picking the winner needs no sort. A one-pass best-by-key index plus m probes costs expected O(n + m) time and O(distinct keys) extra space. A many-to-many join also pays for **every emitted pair**. If both inputs already arrive sorted, a merge can save index space, but duplicate runs may still need buffering.

For a fresh catalog, time construction and all probes together. For a shared snapshot, also time reuse. The [lookup experiment](../examples/README.md#lookup-a-depot-for-each-request) shows how the choice changes with probes per build.

## Preserve the result before changing lookups

- Set an explicit equality policy. Equality and hashing must agree. Keep keys stable while indexed. Handle null separately if the old predicate matched null and the target map rejects it. A sentinel such as the empty string can collide.
- Use `TryGetValue` for retrieval, `Add` on a set for first-seen membership, `TryAdd` for first-wins and assignment for last-wins when available. `ToDictionary` rejects duplicates. For highest priority with first-on-ties, update only on strict improvement. For a group aggregate retain only its state, unless callers actually consume the group.
- If first occurrence defines output order, keep an ordered result and map each key to its slot, or use a generic OrderedDictionary on .NET 9+ when its operations fit. Preserve the original spelling and update the slot's total in the specified numeric type. Relying on dictionary iteration order makes this fragile. For rare misses, avoid eager construction of an expensive default passed to a helper.
- For a string-keyed map probed from spans, see [alternate lookup](text.md). Only after measuring repeated probe or large struct update cost consider `CollectionsMarshal.GetValueRefOrAddDefault` (.NET 6+). It can insert a default before initialization succeeds. Keep the ref local, exclude competing access and finish before adding or removing entries or changing storage. The same structural constraint applies to list views from `CollectionsMarshal.AsSpan`. Prefer ordinary lookups if callbacks could reenter or throw.

## Follow a query all the way to its terminal

1. Is it replayable, stable and cheap? An `IEnumerable<T>` might read a device, run SQL or repeat side effects. Avoid an emptiness probe followed by another pass on an unknown source. Handle empty state in the consuming loop. Use an existing Count or Length, or `TryGetNonEnumeratedCount` (.NET 6+) for a sizing hint. Failure to obtain a hint means unknown.
2. What is demanded? For existence use `Any(predicate)` rather than a complete count. Select one best item with an explicit comparison or suitable `MinBy`/`MaxBy` (.NET 6+) after checking tie, null and empty behavior. For top k from a huge stream consider a bounded heap plus final ordering. Check that k and tie handling justify it.
3. Where does storage grow? Where and Select are normally deferred and streaming. GroupBy generally builds groups before yielding. Enumerating a full OrderBy buffers and sorts, but an ordered First can select in a scan on current speed-optimized LINQ paths. Do not diagnose a mandatory sort from syntax alone. Materialize once for a snapshot, independent lifetime or necessary replay. A list of references is only a shallow snapshot.
4. Can the runtime already do it? Typed array and list iterators, fused predicates, cheap counts and vectorized reductions invalidate blanket LINQ bans. Keep clear queries with pure selectors. Some terminals can skip projections. Replace with a loop for combined state, a necessary early exit, or measured iterator overhead on the actual source type. Test empty, one-shot, mostly-missed, duplicate-heavy and skewed data. Verify checked overflow and floating-point ordering when changing reductions.
