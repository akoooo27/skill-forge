# Background work has a lifetime

Identify who can accept a job, who can still start one after stop, who holds a lease or DI scope, and who records its outcome. A running task is different from a live process, a successful enqueue and a durable acknowledgment.

## Establish the host contract

Inspect the resolved Hosting and Hosting.Abstractions versions, service registration, `HostOptions`, supervisor and outer process deadline. A target framework alone can mislead.

- `IHostedService.StartAsync` is a startup hook. Keep it short, retain the run task, expose readiness explicitly and await or supervise that task. Honor startup failure. `StopAsync` receives a **shutdown budget token** that can already be canceled. Don't assume sequential starts or stops when host options allow overlap.
- `BackgroundService.ExecuteAsync` should represent the whole lifetime, including its workers. With the base implementation before .NET 10 the synchronous prefix could hold up startup. From .NET 10 the entire method runs in the background. Put mandatory startup checks in an awaited startup hook or explicit readiness protocol. Preserve base calls when overriding lifecycle methods.
- In the .NET 10.0.0 base class, stop can cancel scheduling before execution starts. The 11.0.0 implementation checks the startup token before queueing and then uses a noncancelable scheduling token. The body can see stop on entry. Do not put the only admission or cleanup guard inside a body that might never run.
- Since .NET 6 the default Generic Host logs an unhandled background failure and requests host stop. Check overrides such as `Ignore`, which do not restart a failed worker. On 11.0.0 the host can also surface recorded StopHost faults during shutdown. The service's own stop wait and the host monitor are separate. Don't infer exit status, retry or recovery from one log entry. See [release evidence](source-map.md).
- Hosted services registered via `AddHostedService` are singletons. Resolve scoped dependencies inside a fresh scope per independent unit, e.g. `await using var scope = scopeFactory.CreateAsyncScope();` inside the job method. Await **all users** before exiting it. Never queue a captured request service, borrowed buffer or mutable request object.

## Choose the stop policy before wiring tokens

| Phase | Finish accepted work | Abandon where allowed |
|---|---|---|
| Fence | Atomically stop admitting. For a wait-mode inbox use successful write as acceptance and writer closure as the cutoff. Settle competing writes. | Same fence. Also serialize the start decision with stop if starting a new job after stop is forbidden. |
| Quiesce | Stop external pulls, settle reserved producers and complete their output after the last allowed write. Keep readers alive. | Signal stop to blocked reads, writes, pending source moves and active handlers. Record rejected or abandoned items including ones just dequeued. |
| Settle | Drain and await active handlers under the remaining budget. | Join cleanup, classify partial effects and release leftover payloads once no worker can claim them. |
| Deadline | Escalate to the agreed abort or supervised handoff policy. | Identify any survivor, last confirmed effect, responsible owner and recovery path. |

A volatile `accepting` flag checked before an awaited write leaves a race. If a caller was promised acceptance **before** enqueue, count reservations under the same gate as shutdown, wait for those producers while consumers are live, and let only their coordinator complete the writer. Avoid awaiting under the gate. Handle producer failure too.

**Order trap.** Trace across services. The .NET 11.0.0 Generic Host normally stops services sequentially in reverse registration order under one host budget. If the reader's stop waits for closure performed only in the producer's later stop, neither can finish normally. Signal the producer before joining the reader or coordinate the fence and drain together. Check actual options and avoid giving each phase the full process deadline.

**Token trap.** Base `BackgroundService.StopAsync` signals the execution stopping token, then can stop waiting when the budget expires. Passing that stopping token straight to every reader and handler implements cancellation, which can interrupt a promised drain. For draining, close intake before calling base, use a separate abort signal for accepted work, connect escalation to the budget, and track actual execution and cleanup. Never wait for readers to finish before signaling end of input. A failed consumer must also release [blocked upstream writers](pipelines.md).

If work ignores stop, deadline expiry doesn't make disposal safe. A handoff must retain every dependency independently of host disposal. If impossible, report unfinished work, isolate or terminate under the agreed supervisor policy, and recover from durable evidence where required. Process kill can skip stop entirely. In-memory buffering alone cannot ensure recovery.

## Concurrent stop and disposal

For a reusable component that promises a single close, try pausing a send inside its delegate **before it returns a task**. A snapshot of returned tasks misses it. Under one gate, reject after cutoff or count the reservation. Run external code outside. Retire once on synchronous throw or actual settlement, even when the caller stopped waiting.

Under that same gate the first stop closes admission and publishes one shared completion. The transition to **closed admission and zero reservations** selects exactly one closer. Run it outside the gate. Observe close faults at the owner even if the last stop wait cancels. Keep the original outcome for concurrent and later observers. A callback may itself request stop, so assigning `closing ??= CloseAsync()` is unsafe if the synchronous prefix can reenter before assignment. Use a prepublished promise or an initially incomplete drain signal. Consume a single-use `ValueTask` once and share a `Task`. No participant may join shutdown while shutdown waits for that participant.

## Recurrence and verification

`System.Threading.Timer` callbacks can overlap. An async void timer hides failures. For a single periodic loop (.NET 6+) await `PeriodicTimer.WaitForNextTickAsync(token)` and then the **whole** job before the next wait. One waiter at a time. Ticks can coalesce. Delay after each completion for a fixed gap instead. If every tick matters, define bounded catch-up and missed-run recovery. For skipped runs use atomic admission with release in finally.

Gate one active job, buffer a second, then race a third offer with stop. Record accepted IDs and reject offers after the cutoff. Check each accepted ID ends in exactly one accounted state, including any active or explicitly transferred survivor. Test immediate stop before readiness, handler failure while full, normal drain and a dependency still running at expiry. Release deliberately stalled work and join it in the test. [L13](../examples/Pipelines.cs) exercises the base service directly. Verify actual host failure policy and process grace period separately.
