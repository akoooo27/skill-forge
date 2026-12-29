# Reconstruct one failure before changing concurrency

Work from existing evidence within permitted access. Match process, deployment, runtime, symbols, load and time window. Record **observed**, **inferred**, **unknown** separately. A line can prove a possible defect without proving it caused this incident. Correlate operation ID, admission, start, resource identity, stop request, effect, release and terminal outcome. Avoid sensitive payloads and unbounded metric labels. Thread IDs can change across awaits.

## Choose the next observation

| Observation | Competing causes | Discriminating evidence |
|---|---|---|
| UI hangs on cache misses | Dispatcher blocked on captured continuation, expensive synchronous prefix, callback cycle | Compare repeated UI stacks with pending I/O completion and posted callbacks. Force inline hit then gated miss. CPU stacks in parsing point elsewhere. |
| Requests back up with little CPU | Pool starvation, dependency stall, exhausted client slots | Trend worker count, queue, completions and dependency latency. Many blocked workers in sync waits plus thread growth support starvation. Requests suspended at a common dependency with available workers suggest downstream trouble. Queue length can be zero during starvation. |
| Many waits on one monitor | Long owner, convoy, deadlock | Find holder and its dependency across samples. A changing owner with slow progress suggests contention. A closed cycle of mandatory waits with no escape explains deadlock. |
| Busy, no progress | CAS retries, opposing backoffs, CPU saturation | Compare useful commits per attempt, samples in retry loops and per-owner progress. Livelock has activity without progress. Starvation can affect one waiter while others progress. |
| Incorrect totals despite concurrent collections | Split decision, unsafe publication, repeated input | Trace both reads and both responses for the same key and object identity. Force the overlap with unique inputs. Compare a serial replay. |
| Empty inbox but stop hangs or results vanish | Work already claimed, detached child, incomplete writer, resource disposed early | Reconcile accepted IDs against queued, active, terminal and handed-off sets. Follow the returned task to last use. Check the first fault before secondary closure or cancellation. |

Draw directed dependencies, e.g. handler → permit → parent → handler. Include available counts, alternative winners, timeouts, dispatchers, continuations and inactive readers. A cycle involving one optional wait may be escapable. A full queue with the last reader gone can stall forever without a cycle.

**Hidden join.** A thread holds a gate and disposes a cancellation registration. A callback on another thread is already running and needs that gate. Disposal can wait for the callback. Correlate the registration, target and monitor owner. Two matching stacks from unrelated requests do not prove this cycle. Finish the protected decision under the gate, then dispose outside if the contract requires callback quiescence. A callback unregistering itself cannot join its own exit. Test both winners with a watchdog and verify the backlog drains after recovery.

## Evidence ladder

Use existing metrics first. When authorized on the correct target, check tool availability and version. Even diagnostic attachment can perturb production. Bound duration, access and retention. Avoid capturing customer data. Prefer a representative reproduction.

1. `dotnet-counters monitor -p <pid> --counters System.Runtime` for trends. On recent runtimes look for `dotnet.thread_pool.thread.count`, `dotnet.thread_pool.queue.length`, completed work deltas from `dotnet.thread_pool.work_item.count` and `dotnet.monitor.lock_contentions`. Older tools show different names. Monitor counts miss async semaphore queues. Compare against throughput and actual CPU limits.
2. `dotnet-stack report -p <pid>` for repeated managed stacks. Locate user frames around blocking calls and holders. Suspended tasks may have no running stack. For intermittent problems choose a bounded `dotnet-trace` collection with the relevant contention, wait or task events supported on that runtime. Sampling alone can miss waiting time.
3. For an authorized dump use `dotnet-dump analyze` with `clrthreads`, `clrstack -all`, `syncblk` for monitors and `dumpasync` where supported for task chains. Check tool help and symbols. A snapshot cannot establish duration or prove an absent event. Dumps can pause a service and contain secrets.

Reduce intake or isolate the affected path within authorization while preserving evidence and the fate of accepted work. More pool threads may temporarily alter symptoms without removing a dependency cycle. Verify recovery under comparable load with declining backlog, restored throughput, bounded waits, accounted outcomes and a repeated stop.

## Build a regression that can fail

- Derive assertions from the promise. For a last slot, gate caller A after reading availability. Admit B before releasing A. On a corrected serialized path, avoid a barrier that requires **both** participants inside an exclusive region. Gate at the boundary, release A independently and assert one success, one rejection and zero free slots.
- Use controlled dependencies or `TaskCompletionSource<T>` with asynchronous continuations. Signal entry, inspect the pending state, then release. Exercise both already-completed and delayed awaits. A delay or `Task.Yield` alone cannot establish a particular order.
- Inject synchronous startup failures, multiple faults, cancellation waiting and holding, loss of the last consumer, early break and cleanup errors where relevant. Inspect task states, all effects, restored permits and scope disposal after joins. Test success competing with cancellation on both sides of commit.
- Bound the experiment outside the code that might block. A wait timeout alone can leak work. Release gates and join in cleanup, or run deliberate hangs in a disposable process with an independent watchdog. Demonstrate the broken path fails for the intended reason and the safe control passes. Repeat with varied schedules, recording seeds and constraints where possible. Stress can discover counterexamples, never establish absence.

For a small decision, enumerate the legal orders. Split two callers into read/attempt steps `aA` and `bB`. Merge while preserving each caller’s order. For each of the six schedules compare both return values and final state against the contract. [L19](../examples/State.cs) catches a false success even with atomic writes. State the abstraction. This exercise assumes indivisible steps and cannot detect a missing memory barrier or unmodeled callback.

[The lab](../examples/README.md) gives controlled schedules and their limits. Use the application's actual host, dispatcher, provider or deployment for claims about those environments.
