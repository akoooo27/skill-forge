# Concurrency correctness lab

The [console project](ConcurrencyLab.csproj) uses SDK 11 and the .NET 11 and ASP.NET Core 11 shared frameworks, with no external packages or services. From the repository root, run a disposable copy. For an installed plugin, set `src` to this directory.

```sh
src=plugins/concurrency/skills/dotnet-concurrency/examples
lab=$(mktemp -d)
cp "$src"/*.cs "$src"/*.csproj "$lab/"
(cd "$lab" && dotnet build -c Release && dotnet run -c Release --no-build)
```

Expect 20 `PASS` lines and exit 0. The [runner](Program.cs) stops at the first failure (exit 1). A dedicated thread ends the lab process with exit 124 after 15 seconds per case, even if the test blocks before returning a task. Check the last `RUN` line. A watchdog trip needs investigation. It alone cannot establish a deadlock. Run this as a standalone process only.

The cases use gates, paired callers and observable task states. A deliberate defect passes **only when its predicted consequence occurs**. These are selected schedules on .NET 11. For the contract behind a runtime observation, see the [source map](../references/source-map.md).

## State and permits

Open [State.cs](State.cs).

| Case and contract | Schedule and expected evidence | Limit |
|---|---|---|
| L01 · Count both updates | Pause both increments after sampling zero. Two volatile writes leave 1. Two atomic increments leave 2. | One counter. A multi-field transition needs its own proof. |
| L02 · Notify once per retained entry | Rendezvous inside two factories. Both callers obtain the same result, but forcing each candidate sends twice. Evaluate only the returned `Lazy` to send once. | No removal, failed initialization, crash or retry. The factory barrier has its own five-second guard. |
| L03 · A parent and child must progress | The parent holds the only permit while joining a child that needs it. Cancel the child's wait to unwind this cycle. Release before joining and one child visits. | Moving the child outside is valid only if it can run in a separate critical section. |
| L04 · Only an owner releases | Cancel a queued waiter with the holder still inside. No entry or spare permit until the holder releases. | Acquisition cannot win this schedule. |
| L05 · Failure returns a permit | Fault the active body with a second call waiting. The original fault escapes, the next body enters and one permit remains. | No assertion about fairness. |
| L19 · Report only a successful reference exchange | Enumerate every merge of two read/attempt pairs. An equal replacement makes record equality report two false wins across six schedules. Identity agrees with the final stock in all six. | A sequential model using real CAS operations. No retries, object reuse, memory reordering or fairness model. |

## Tasks, effects and lifetimes

Open [Tasks.cs](Tasks.cs).

| Case and contract | Schedule and expected evidence | Limit |
|---|---|---|
| L06 · Preserve failures and join partial starts | Factory two throws synchronously. Cancelling one triggers a throwing callback. Pause cleanup, check the batch is pending, then fault cleanup. All three errors survive. | Finite, valid factories. This policy aborts on synchronous startup failure and waits for cooperative children. A returned faulted task alone does not request sibling cancellation. |
| L07 · Report both faults | Supply a cancelled task and fault two pending tasks in sequence. The join stays pending after the first fault. Await exposes one fault and the join retains both. | No promise about the chosen exception or its order. |
| L08 · Account for a late write | Time out a wait immediately while saving is gated. Release and join the original operation. One write happens after timeout. | This owner permits the late effect. A stricter contract needs a guard before commit. |
| L14 · Preserve known success | Cancel before entry for zero writes, or between commit and reply for one. A late token check reports cancellation after the write. Returning the receipt preserves success. | The effect is known locally. A lost remote reply can leave it unknown. |
| L15 · Keep a stream alive | Gate a pending append. Disposing first faults the write. Joining inside the lifetime leaves one byte. | A single writer on a memory stream. |
| L16 · Distinguish throws from task states | A plain factory throws at the call. An `async Task` body throwing before suspension returns a faulted task for a format error and a cancelled task for a cancellation exception. A running `Task.Run(Action, token)` delegate cancels its own source, then throws with a different cancelled token. Await throws `OperationCanceledException` from a faulted task. | Compare these specific creation paths. Exception type alone cannot classify every operation. |
| L20 · Relay the original task state | Cancel a pending wait. Later fault the source with an OCE. An async forwarding method becomes canceled. Copying the completed outcome retains the fault and original error. | Tests one error on .NET 11. No tie-breaking rule for simultaneous completion and cancellation. |

## Pipelines and stopping

Open [Pipelines.cs](Pipelines.cs).

| Case and contract | Schedule and expected evidence | Limit |
|---|---|---|
| L09 · Cap active bodies at three | Hold the first wave until three enter, check every entry against the cap, then release. Each of 20 indices finishes once and none remain active. | Saturation is an observation with this scheduler. No bound on nested requests, bytes or other runs follows. |
| L10 · Release stranded writers | Fail the only consumer with item 0 in hand, 1 queued and 2 and 3 blocked. Close with the failure. Both pending writes fault. Remove and account for 1 before observing the reader's fault. | Exact exception wrapping is tested on this runtime. No retry or durable recovery. |
| L11 · Finish after all producers | Delay one of two producers. Early closure rejects its write. Let one coordinator close after both finish and both items arrive. | Capacity fits all items. To exercise backpressure and faults use L10. |
| L12 · Await iterator disposal | Break after the first row. Hold the iterator's asynchronous cleanup and verify the consumer stays pending. Release cleanup. No second advance occurs. | Separate background producers would need separate supervision. |
| L13 · Stop admission and drain | Stop a `BackgroundService` with job 1 gated and 2 queued. Reject 3. A normal stop waits for both. Expire the stop wait in a second run and observe that execution is still pending. The test owner releases and joins it before disposal. | Direct service lifecycle calls, cooperative jobs and an owner that can outlive the wait. Real process exit can interrupt a drain. The sample deliberately ignores the stopping token for accepted jobs. |
| L17 · Account for loss | Fill a one-slot `DropWrite` channel. `TryWrite` succeeds and `WriteAsync` completes. The callback records 2 and 3 dropped and the reader gets only 1. | Sequential writer. Concurrent callbacks need a thread-safe sink. |
| L18 · Preserve a sink fault through iterator cleanup | A pending write needs space. An outer catch cannot cancel it until disposal joins it. Rescue the broken path externally. Stopping before the join lets the original failure escape unaided. | One producer and a cooperative channel write. No failing disposal in the safe path. |

## Check that a regression is visible

In the **scratch copy only**, replace `Interlocked.Increment(ref count)` in L01 with `Volatile.Write(ref count, before + 1)`. Rebuild and run. Expect exit 1 at L01 with the assertion for the atomic path. Restore the file from this directory and rerun all cases. A compile error or watchdog exit would be inconclusive for that mutation.
