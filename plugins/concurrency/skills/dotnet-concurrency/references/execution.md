# What executes, where and when

Concurrency means overlapping lifetimes. Parallelism means simultaneous execution. Asynchrony lets a caller continue without blocking for completion. Threads execute code. Two UI operations can race on one thread across an await, and a thousand pending network operations need no thread each.

## Trace the real delegate

| Work | Fit | Trap |
|---|---|---|
| Naturally asynchronous I/O | Call the async API, propagate the token, await the result. Start independent calls before joining if the budget allows. | Wrapping it in `Task.Run` adds scheduling and still needs ownership. A blocking API wrapped that way still occupies a thread. |
| Significant CPU work on a UI path | Offload isolated computation with `Task.Run`, check cancellation inside it, marshal the result back if still current. | A scheduling token can prevent startup. Once running the delegate has to cooperate. Moving request CPU work between pool threads adds no server capacity. |
| Blocking legacy dependency | If it must run, isolate behind bounded admission, finite dependency timeouts and a supervised, limited set of workers. | An unbounded queue or a dedicated thread per request moves the outage. |
| Custom scheduler or creation options | Make scheduler and options explicit. `Task.Factory.StartNew(async () => ...)` ordinarily returns `Task<Task>` or `Task<Task<T>>`. Use `Unwrap()` or await both layers. | Default factory scheduling can inherit the current task scheduler. The outer task can succeed while inner work is suspended. `Task.Run(Func<Task>)` proxies the inner task on the default scheduler. |
| Async callback | Require a task-returning delegate and a caller that awaits it. | `Action<T>`, synchronous `Parallel.ForEach`, and some timer APIs turn an async lambda into `async void`. The caller loses completion and cannot catch later failures. |

A `Task` represents completion. `Task<T>` adds a result. Neither promises its own thread. Keep the handle through cleanup. Prefer these reusable handles for sharing, caching and composition. Respect `ValueTask` and `ValueTask<T>` as single-consumption values by default. A source may recycle its storage. Await once **or** call `AsTask()` once and share that task. Copies still refer to the same operation. Avoid polling `Result` before completion or mixing consumption methods. Existing hot synchronous paths can justify ValueTask when measured.

## Walk both paths through an await

An ordinary C# async task method starts executing on the caller's path. Its state machine can run all the way through completed awaits before returning. On an incomplete await it stores state, arranges a continuation and yields control. Inspect any lock, borrowed memory, request service or stale decision carried across that point. An async iterator defers its body to enumeration.

- With a normal capturing task await, look first for a relevant custom `SynchronizationContext` (often a UI dispatcher), then a non-default `TaskScheduler.Current`. Neither implies a dedicated thread in general. A UI continuation may require the dispatcher. ASP.NET Core normally lacks classic ASP.NET's request synchronization context. Inspect custom schedulers and tests.
- `ConfigureAwait(false)` declines that scheduling requirement for **this await**. It neither forces suspension nor promises a thread switch. It does not configure the callee or subsequent awaits. Each later await considers the context and scheduler where it runs. Use it on context-independent library paths consistent with their callback contract. Preserve affinity where needed, or explicitly dispatch UI access. A caller's `GetAwaiter().GetResult()` still blocks if incomplete even with `ConfigureAwait(false)`.
- `ExecutionContext` normally flows ambient values such as `AsyncLocal<T>` separately. A mutable object stored there can remain shared. Never infer request lifetime, serialization or exclusive access from context flow.

**UI schedule.** A click blocks on `LoadAsync().Result`. The cache hits and the method completes inline. On a miss it awaits I/O and posts completion to the very dispatcher blocked by the click. Await through the UI boundary. An event handler may need `async void` there. Catch/report errors there, delegate the work to a testable Task method and restore UI state on exit. A completed result read cannot explain a blocking cycle.

Now try a second click while the first is suspended. If latest search wins, allocate a generation on the UI thread and recheck it on that same thread immediately before rendering without another yield. Cancel old work to save effort, still observe it. If both actions must commit, rejecting or serializing duplicate entry may fit better. Pumping messages to work around the block can run callbacks against incomplete state.

## Converting callbacks

For a one-shot completion use `new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously)`. Publish consistent state and capture the result under the gate. Signal outside it. This option avoids inlining registered continuations as part of completion. Another thread may still run them immediately, and a later await of the completed task can run inline.

1. Set up ownership before subscribing or starting. Both may invoke the handler synchronously. Correlate the event with the operation. Keep a stable handler for removal.
2. Map result, fault and cancellation to `TrySetResult`, `TrySetException` and `TrySetCanceled(token)`. Exactly one transition wins. Protect any accompanying effect as well. Doing a send and **then** trying to win cannot deduplicate the send.
3. Handle startup throws, late callbacks, unsubscribe and registration disposal on every path. Removal need not stop a callback already in flight. Preserve resources until quiescent. Canceling the promise alone cannot stop the producer. See [ownership](ownership.md).
