# Who is still running when this returns?

Draw a line from each start to a terminal observation and the last use of each dependency. Include partial startup, timeout, cancellation and disposal. A scope ending before that line is a defect unless lifetime has been transferred with the work.

## Choose the completion contract

| Need | Operation | Remaining obligation |
|---|---|---|
| All results from a finite affordable set | Keep the task from `Task.WhenAll`. It finishes after every input. Successful generic results follow input order. | Any fault wins over cancellation, then cancellation over success. Inspect the joined task's `Exception` for all faults and individual handles for identity and canceled items. Await can throw one, including an aggregate supplied as a fault. Avoid relying on exception order. |
| First completion | Await `Task.WhenAny`, then await the returned task. For first **success**, remove failed or canceled winners and continue under a budget. | The outer task succeeds even for a failed winner. Decide ties and all-failed behavior. Cancel only owned losers and observe them all. |
| Wait until a deadline or caller exit | `Task.WaitAsync` (.NET 6+) bounds the wait. Older targets can race a delay with `WhenAny`, disarm the delay and inspect the winner. | It doesn't signal the operation. A `TimeoutException` could come from the operation itself. Preserve the original task and identify which boundary expired. |
| End request before work ends | Hand off immutable input and admission responsibility to a bounded, supervised owner. | Require positive acceptance, independent scope, fault reporting, capacity release and a [stop policy](hosting.md). A discard, log-only continuation or request-scoped closure leaves obligations open. |

### Partial startup and early failure

A non-async factory, argument expression, source enumerator or task sequence materialization can throw synchronously. In `await Task.WhenAll(items.Select(Start))`, A may start, B may throw and the caller may never receive a join. An exception **inside** an `async Task` body, even before suspension, instead completes its returned task with failure or cancellation. Test both.

For a small group, keep a list outside the startup try. Append each valid handle immediately. Catch startup errors, stop admitting, signal siblings if required and await all recorded tasks even if signaling throws. The starter owns any work it launches before it can return a handle. [L06 and L07](../examples/Tasks.cs) implement a finite group where ordinary task faults allow peers to finish.

If peers can wait indefinitely, **signal at the failing participant** or monitor individual completions while the rest run. A catch around `await WhenAll` arrives too late. Even awaiting results in order can hide a later fault behind a stalled first item. Use one shared stop path, publish the cause before waking peers, avoid blocking inside cancellation callbacks and let an outer owner join everyone, including the reporter. Apply the same rule to source and sink faults, premature success and cancellation that would leave a dependent waiting. See [pipelines](pipelines.md).

Decide how to report simultaneous exits. A practical policy keeps the initiating fault, retains independent failures with item and phase, and labels cancellations caused by shutdown separately. Use a preserved rethrow or `ExceptionDispatchInfo` when propagating one later. Catch cleanup errors separately if both matter. A throw from `finally`, `DisposeAsync` or a cancellation callback can replace the original exception. Observe child tasks directly when an async wrapper would expose only one failure. If the public API returns just the first fault, route additional independent faults to a bounded diagnostic sink. A catch that silently discards a callback failure loses evidence even if the caller still sees the right error.

## Shared work and waiters

Keep the shared task and its resources with the owner. Expose `shared.WaitAsync(callerToken)` to a caller allowed to leave. If pre-canceled calls must always lose, check **before** starting or returning a cache hit. An already completed task can win a wait. If a pending wait must be cancelable during a blocking startup prefix, attach it to the published promise **before** calling the starter. If the caller must also regain control promptly, move the blocking startup to a suitable bounded executor. Conversely, when stop must start even for a canceled caller, initiate shutdown before applying the token to its wait.

When the exact terminal state matters, return the original task where possible. An `async` method that simply awaits it can turn a fault containing an OCE into cancellation and lose additional exceptions. When bridging to a promise on .NET 9+, use `target.SetFromTask(completed)` only after the source settles, or `TrySetFromTask` for competing terminal signals. On earlier targets transfer success, cancellation with its token where available, or `Exception.InnerExceptions` according to **task state**. Classify synchronous startup throws separately.

Assign a permanent observer for failures if all waits can leave. A newly faulted proxy task can itself go unobserved. Specify whether reporting is per operation or per exception. A single failed task can contain two independent errors. Inspect `task.Exception.InnerExceptions` for both, even if awaiting it exposed only one. Observe new faulted copies too, without double-reporting. Ensure a failed reporter cannot strand a promise. [L20](../examples/Tasks.cs) contrasts forwarding and copying a fault.

## Cancellation is a request

- The creator owns a `CancellationTokenSource`. Pass tokens to participants. Use a linked source for local stop plus parent cancellation. Canceling it does not cancel parents. Dispose registrations and owned sources after use, coordinating concurrent cancellation and disposal. Disposing a source does not signal stop.
- Check before expensive startup and between bounded CPU chunks. Pass the token into queue, permit, I/O and iterator waits. Don't skip mandatory cleanup just because the operation token is canceled. Supply a separate cleanup budget and escalation owner where necessary.
- `Register` can run synchronously before it returns if already canceled. `Cancel()` can run callbacks inline, block and throw an aggregate. Timer-triggered cancellation also needs nonthrowing callbacks. Registration disposal can wait for an executing callback. Initialize first, keep callbacks short, idempotent and synchronous, cancel and unregister outside locks a callback needs. Avoid `async void` registrations. When using `CancelAsync` (.NET 8+), track the initiating call and its failures separately from joining the work.
- Classify by contract, task status and cause. An uncaught `OperationCanceledException` (OCE) cancels a C# async Task method. A synchronous delegate scheduled with a task token can finish normally despite cancellation. For cancellation acknowledgment by throwing, it needs that requested token. An unrelated OCE can fault it. A faulted task can even contain OCE as its error. A broad catch or rethrow through an async wrapper can silently reclassify such failures. Check the expected token where guaranteed, upstream state and recorded faults. A linked token alone cannot identify the first cause.

## Decide at the effect boundary

| Interruption | Safe response under a no-late-mutation contract |
|---|---|
| Already canceled, or waiting for access | Decline before admission where possible. Release only after actual acquisition. Make competing acceptance and stop outcomes explicit. |
| Computing a tentative result | Keep it private. If cancellation must win until commit, serialize the **cancel transition** and the **publish transition** with one gate or state machine. A token check followed by a separate write leaves a gap. Specify whether requesting cancellation or winning that transition is decisive. |
| Irreversible effect confirmed | Return the receipt or documented committed outcome. Suppress a late cancellation check that would invite a duplicate. Finish required bookkeeping independently. |
| Effect uncertain | Report uncertainty, preserve the operation identity and assign reconciliation. A timeout cannot establish rollback or permission to replay. |

**Five-second limit.** Start one monotonic budget before queueing. Subtract elapsed time before each phase. Reject exhausted work, never turn a negative remainder into an infinite timeout. Repeated `CancelAfter` calls can reset the timer. Link caller and budget, pass the token down and await final cleanup. Cooperative cancellation can exceed five seconds. If the caller must leave on time, transfer ownership before returning, keep dependencies alive and fence stale commits. Before starting, trace **both directions** of the data transfer. Copy caller-owned inputs into an immutable work item or retain an explicit lease on them. A timed-out request may dispose its stream or reuse its array immediately. Copy a result that aliases rented storage before returning the rental. With an uncooperative writer and no commit fence, prompt return and guaranteed absence of later writes cannot both be promised. A retry is a separate decision.

Force timeout while holding the write behind a gate. Check the immediate response, then release, join and inspect late effects, exceptions, resource lifetime and admission capacity. Repeat with cancellation just after commit. [L08, L14–L16](../examples/Tasks.cs) separate these observations.
