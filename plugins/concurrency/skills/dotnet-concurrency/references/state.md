# Make one decision visible as one decision

Trace every read, write and alias, including code called indirectly through equality, logging, events and disposal. Name the **linearization point** where each successful or rejected operation can appear to take effect between invocation and response. A workflow with externally visible intermediate states may instead need explicit transitions and recovery.

**Example.** In a coordinator, free and used start at (1, 0). A reads free, B transfers the slot, A reads used. A reports (1, 1). Each read can be perfectly atomic and individually locked. Supply one snapshot under the same gate as the transfer, or publish one immutable pair. Readers must fetch that pair once. Split fields or two independent snapshot reads reintroduce the bug.

## Choose the smallest protection

| Requirement | Mechanism | Proof obligation |
|---|---|---|
| No competing updates | Local variables, immutable input, disjoint partitions or a single mutator | Ownership covers nested mutable objects. After handoff the old owner stops mutating. A single reader spawning overlapping handlers loses serial ownership. |
| Short synchronous transition | Private stable gate shared by all contenders | Cover the decision, mutation and reads that require a consistent view. Preparing the next state before assignment can avoid partial changes on exceptions. Releasing a lock cannot undo writes. |
| Single-word transition | `Interlocked.Increment`, `Exchange` or `CompareExchange` on a supported location | One increment is atomic. A separate “if below quota” check is still outside it. Use a gate or a compare/exchange loop that checks and recomputes on each retry. |
| Publish one finished snapshot | Type initialization, a lock, or release write and acquire read on the same reference | Initialize fully before publication. Keep contents immutable. Observing a published reference orders prior initialization, without guaranteeing the freshest value or protecting later mutations. |
| Exclusivity or a finite budget across awaits | `SemaphoreSlim(1, 1)` or `SemaphoreSlim(n, n)` | Every actual acquisition releases exactly once. No thread ownership check, recursion guarantee or guaranteed waiter order. |
| Measured read-heavy contention | Consider `ReaderWriterLockSlim` after testing simpler locks or snapshots | Thread-affine. No await. Use upgradeable read before a possible upgrade. Only one upgrader, ordinary readers may coexist with it. Account for writer delays and avoid depending on fairness. |

### Gates, conditions and visibility

- With C# 13 and .NET 9+, a statically typed `System.Threading.Lock` in `lock` uses its scope protocol. An ordinary private `readonly object` uses `Monitor` and works on older targets. Casting a Lock to object or passing through generic code can silently change the protocol. Never mix the two on one gate. Avoid public locks, interned strings, types and per-call gates for shared data.
- Avoid nested acquisition when a single gate covers the invariant. Otherwise define one stable total order, including tie handling and aliases, and follow it on every path. For transfers, both A → B and B → A acquire the lower unique account ID first. Release in reverse order even on exceptions. A hash alone can collide. Include callbacks, joins and other waits in the [dependency graph](diagnosis.md).
- Never suspend while owning a thread-affine lock. C# forbids `await` in a `lock` body. Hand-written `Monitor.Enter` across an await can resume on a different thread or admit unrelated work on the original thread. Keep synchronous regions short.
- A recursive lock can admit a callback on the owning thread while invariants are broken. Snapshot the notification under protection, finish the change, then invoke external code after release. If notifications must be ordered, assign sequence and enqueue under the same decision with bounded, non-reentrant admission or use a single owner. Sending after unlock alone can reorder.
- For a synchronous condition use the same ordinary monitor for both the predicate and the update. Inside `lock (gate)`, loop `while (!ready && !closed) Monitor.Wait(gate);` and handle both outcomes. Wait releases this monitor, then reacquires before returning. Update and pulse under that gate. A pulse has no stored credit. Multiple predicates may need `PulseAll`. Never assume a wake grants the item.
- Atomic access prevents tearing of that access. Visibility concerns what a reader can observe. Ordering constrains relative observations. `Volatile.Read` orders later accesses after it, `Volatile.Write` orders earlier ones before it. Use matching synchronization on every path. A volatile read followed by a volatile write can still lose an update. Two writers replacing an immutable root based on the same old root also lose data.
- In a compare-and-swap (CAS) loop, recompute from the newly observed state after a loss. Keep speculative work free of effects. System progress can coexist with one caller starving.

**Two different identity traps.** For a class reference, test `ReferenceEquals(Interlocked.CompareExchange(ref root, next, seen), seen)`. A competing writer can install a distinct record with equal fields. The exchange then fails but `==` can report success. [L19](../examples/State.cs) enumerates both callers’ steps. Conversely, if the exact object is removed and reinstalled (A → B → A), even reference CAS can succeed. If intervening changes matter, publish a fresh immutable wrapper per change, never reinstall an old one, or serialize the transition. A lock around only the final comparison still misses that history.

### Permit ownership

```csharp
// gate outlives all users. If WaitAsync throws cancellation, this call acquired nothing.
await gate.WaitAsync(token);
try
{
    token.ThrowIfCancellationRequested(); // if abandoning before start is allowed
    await UseAsync(token);
}
finally { gate.Release(); }
```

A grant can win a cancellation race. Decide release from the acquisition outcome, never the token state. For timed acquisition enter the try only on `true`. Never test `CurrentCount` for permission. Do not apply a separate timeout wrapper to an uncanceled acquisition and forget it. It can acquire later with nobody to release. A parent that holds the last permit while awaiting a child requiring it has a cycle even if every wait is asynchronous. Move the child out only if the invariant allows, or split into a gated outer method and an already-protected core. Test [L03–L05](../examples/State.cs).

### Collection boundaries

A concurrent queue's `TryDequeue` claims one item. A separate count gives no reservation or completion protocol. Use a [channel](pipelines.md) for asynchronous pressure and close. Concurrent dictionary operations protect the mapping. Mutable values, multi-key transfers and check-then-act sequences need their own policy. Avoid assuming enumeration is a point-in-time snapshot.

Two callers miss the same key. Both `GetOrAdd` factories notify, one candidate is stored and both callers receive it. `AddOrUpdate` can retry delegates too. Pure duplicate computation may be acceptable. For one in-process initialization per retained key, race cheap `Lazy<T>` wrappers in execution-and-publication mode and evaluate **only the returned wrapper**. [L02](../examples/State.cs) counts effects. Removal, restart or an uncertain notification breaks any global once-only claim.

### One load per key

A retained `Lazy<Task<T>>` can share initialization including failures. In execution-and-publication mode a recursive `Value` access during the factory can throw. If startup can reenter, or failure must permit retry, trace this schedule before choosing a wrapper.

1. A claims a slot. Its loader calls back for the same key **before returning a task**. Publish a fresh promise under the gate first. Only the winner starts the loader, outside the gate. Reentry can obtain a wait. A loader that depends on its own result still creates a cycle.
2. B invalidates and C replaces the slot. A finishes late. Keep A's promise for A's waiters. Complete it without writing the key again. For eviction, test identity and remove **under the same gate** as replacement. Checking identity then calling a separately synchronized remove-by-key can evict C.
3. If immediate retry is promised, retire before notifying observers who might retry. Handle a synchronous throw like any other failed start. The owner must [observe and relay the outcome](ownership.md#shared-work-and-waiters) even after every caller leaves. Bound outstanding loads independently of key count if invalidation can strand old work.
