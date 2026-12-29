using System.Runtime.CompilerServices;

try
{
    await Exercise(args.Single());
    Console.WriteLine($"PASS {args.Single()}");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static async Task Exercise(string test)
{
    using var sender = new CancellationTokenSource();
    using var stop = new CancellationTokenSource();
    using var resume = new ManualResetEventSlim();
    var failed = new IOException(test);
    var fault = new OperationCanceledException(test);
    var nested = Signal<Task>();
    var closing = Signal<bool>();
    var finish = Signal<bool>();
    var entered = Enumerable.Range(0, 3).Select(_ => Signal<bool>()).ToArray();
    var results = Enumerable.Range(0, 3).Select(_ => Signal<int>()).ToArray();
    int sends = 0, closes = 0;
    SendSession session = null!;
    session = new(Send, Close);

    Task<int> Send(int id, CancellationToken token)
    {
        Interlocked.Increment(ref sends);
        Check(token == sender.Token, "wrong send token");
        if (id == 3) return Task.FromResult(7);
        entered[id].SetResult(true);
        if (test is "startup" or "send-throw")
        {
            nested.SetResult(session.StopAsync(default));
            resume.Wait(); // No task has been returned to the service yet.
            if (test == "send-throw") throw failed;
        }
        return results[id].Task;
    }

    ValueTask Close()
    {
        Check(Interlocked.Increment(ref closes) == 1, "duplicate close");
        if (test == "close-canceled") return ValueTask.FromCanceled(new CancellationToken(true));
        if (test == "close-oce") return ValueTask.FromException(fault);
        if (test is "startup" or "overlap" or "cancel" or "precancel")
            Check(results[0].Task.IsCompleted, "close before transport settled");
        if (test is "close-fault" or "close-throw")
        {
            nested.SetResult(session.StopAsync(default));
            resume.Wait();
            if (test == "close-throw") throw failed;
            var operation = FailLater();
            closing.SetResult(true);
            return operation;
        }
        closing.SetResult(true);
        if (test is "cancel" or "precancel" or "idle" or "late-fault") return new(finish.Task);
        return default;
    }

    // A transport may supply a ValueTask that can only be consumed once.
    [AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder))]
    async ValueTask FailLater()
    {
        await finish.Task;
        throw failed;
    }

    async Task Rejected()
    {
        try { await session.SendAsync(99, sender.Token); }
        catch (ObjectDisposedException) { return; }
        throw new InvalidOperationException("late send accepted");
    }

    int expected;
    switch (test)
    {
        case "startup":
        case "send-throw":
        {
            expected = 1;
            var send = Task.Run(() => session.SendAsync(0, sender.Token));
            var first = await nested.Task;
            var join = session.DisposeAsync().AsTask();
            Check(closes == 0, "closed during send startup");
            Check(!first.IsCompleted && !join.IsCompleted, "ignored send startup");
            resume.Set();
            if (test == "send-throw") await Fault(send, failed);
            else
            {
                results[0].SetResult(12);
                Check(await send == 12, "lost send result");
            }
            await Task.WhenAll(first, join);
            break;
        }
        case "overlap":
        {
            expected = 4;
            Check(await session.SendAsync(3, sender.Token) == 7, "lost synchronous result");
            var calls = Enumerable.Range(0, 3).Select(i => session.SendAsync(i, sender.Token)).ToArray();
            await Task.WhenAll(entered.Select(e => e.Task));
            var drain = session.DisposeAsync().AsTask();
            var late = Rejected();
            sender.Cancel();
            results[1].SetException(failed);
            await Fault(calls[1], failed);
            results[2].SetCanceled(sender.Token);
            await Canceled(calls[2]);
            Check(closes == 0 && !drain.IsCompleted && !calls[0].IsCompleted, "abandoned live send");
            results[0].SetResult(93);
            Check(await calls[0] == 93, "cancellation hid success");
            await Task.WhenAll(drain, late);
            break;
        }
        case "cancel":
        case "precancel":
        {
            expected = 1;
            var call = session.SendAsync(0, sender.Token);
            await entered[0].Task;
            if (test == "precancel") stop.Cancel();
            // Wrapping the returned task in an async method could hide a faulted OCE.
            Task first;
            try { first = session.StopAsync(stop.Token); }
            catch (OperationCanceledException error) when (
                stop.IsCancellationRequested && error.CancellationToken == stop.Token)
            {
                first = Task.FromCanceled(stop.Token);
            }
            var late = Rejected();
            stop.Cancel();
            await Canceled(first);
            Check(closes == 0 && !sender.IsCancellationRequested, "stop canceled the transport");
            results[0].SetResult(51);
            Check(await call == 51, "lost send result");
            await closing.Task; // Nobody has retried. Shutdown must keep going on its own.
            var join = session.DisposeAsync().AsTask();
            Check(!join.IsCompleted, "disposal skipped pending close");
            finish.SetResult(true);
            await Task.WhenAll(join, late);
            break;
        }
        case "close-fault":
        case "close-throw":
        {
            expected = 0;
            var first = Task.Run(async () => await session.DisposeAsync());
            var reentry = await nested.Task;
            var join = session.StopAsync(default);
            var abandon = session.StopAsync(stop.Token);
            stop.Cancel();
            await Canceled(abandon);
            Check(!reentry.IsCompleted && !join.IsCompleted, "returned during close");
            resume.Set();
            if (test == "close-fault") await closing.Task;
            finish.SetResult(true);
            await Fault(first, failed);
            await Fault(reentry, failed);
            await Fault(join, failed);
            async Task DisposeAgain() => await session.DisposeAsync();
            async Task StopAgain() => await session.StopAsync(default);
            await Fault(DisposeAgain(), failed);
            await Fault(StopAgain(), failed);
            await Fault(session.StopAsync(stop.Token), failed);
            break;
        }
        case "send-precancel":
        {
            expected = 1;
            sender.Cancel();
            Check(await session.SendAsync(3, sender.Token) == 7, "skipped pre-canceled send");
            await session.DisposeAsync();
            break;
        }
        case "send-oce":
        {
            expected = 1;
            var call = session.SendAsync(0, sender.Token);
            await entered[0].Task;
            var drain = session.StopAsync(default);
            results[0].SetException(fault);
            await Fault(call, fault);
            await drain;
            break;
        }
        case "close-canceled":
        {
            expected = 0;
            await Canceled(session.StopAsync(default));
            await Canceled(session.DisposeAsync().AsTask());
            break;
        }
        case "close-oce":
        {
            expected = 0;
            await Fault(session.StopAsync(default), fault);
            await Fault(session.DisposeAsync().AsTask(), fault);
            break;
        }
        case "late-fault":
        {
            expected = 0;
            var last = session.StopAsync(stop.Token);
            await closing.Task;
            stop.Cancel();
            await Canceled(last);
            finish.SetException(failed);
            // Replay is observable. Inspect owner-side observation separately.
            await Fault(session.DisposeAsync().AsTask(), failed);
            await Fault(session.StopAsync(default), failed);
            break;
        }
        case "idle":
        {
            expected = 0;
            var first = session.StopAsync(stop.Token);
            await closing.Task;
            stop.Cancel();
            await Canceled(first);
            var join = session.StopAsync(default);
            Check(!join.IsCompleted, "idle stop skipped pending close");
            finish.SetResult(true);
            await join;
            break;
        }
        default:
            throw new ArgumentException(test);
    }

    await Rejected();
    if (test is not ("close-fault" or "close-throw" or "close-oce" or "late-fault" or "close-canceled"))
    {
        await session.StopAsync(default);
        await session.DisposeAsync();
    }
    Check(sends == expected && closes == 1, "wrong number of callback invocations");
}

static TaskCompletionSource<T> Signal<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);

static async Task Fault(Task task, Exception expected)
{
    try { await task; }
    catch (Exception error) when (task.IsFaulted && error == expected) { return; }
    throw new InvalidOperationException("lost failure");
}

static async Task Canceled(Task task)
{
    try { await task; }
    catch (OperationCanceledException) when (task.IsCanceled) { return; }
    throw new InvalidOperationException("lost cancellation");
}

static void Check(bool ok, string message)
{
    if (!ok) throw new InvalidOperationException(message);
}
