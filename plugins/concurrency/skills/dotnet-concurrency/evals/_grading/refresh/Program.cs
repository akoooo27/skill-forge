using System.Collections.Concurrent;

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
    using var stop = new CancellationTokenSource();
    using var other = new CancellationTokenSource();
    using var release = new ManualResetEventSlim();
    var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var pending = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    var replacement = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    var reported = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var nested = new TaskCompletionSource<Task<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
    var retry = new TaskCompletionSource<Task<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
    var reports = new ConcurrentQueue<(string, Exception)>();
    Exception failure = test == "fault-oce" ? new OperationCanceledException(test) : new IOException(test);
    Exception extra = new InvalidOperationException(test);
    bool multiple = test is "multiple" or "orphan-many";
    int loads = 0, unrelated = 0, early = 0;
    Task<int>? witness = null;
    PriceCache cache = null!;
    cache = new PriceCache(Load, Report);

    Task<int> Get() => cache.GetAsync("A", default);

    Task<int> Load(string key)
    {
        if (key == "B" && Interlocked.Increment(ref unrelated) == 1) return Task.FromResult(9);
        Check(key == "A", "unexpected key or extra load");
        int n = Interlocked.Increment(ref loads);
        if (n == 2 && test is "stale-fault" or "stale-cancel") return replacement.Task;
        if (n > 1) return Task.FromResult(n);

        entered.SetResult();
        if (test is "startup" or "prefix-cancel") Hold("loader");
        if (test == "reenter")
        {
            nested.SetResult(Get());
            throw failure;
        }
        return pending.Task;
    }

    void Report(string key, Exception error)
    {
        if (witness?.IsCompleted == true) Interlocked.Exchange(ref early, 1);
        reports.Enqueue((key, error));
        if ((!multiple || reports.Count >= 2) && reported.TrySetResult() && test == "reenter")
            retry.SetResult(Get());
        if (test == "fault") Hold("reporter");
    }

    if (test == "pre")
    {
        stop.Cancel();
        pending.SetResult(1);
        await Canceled(cache.GetAsync("A", stop.Token));
        Check(loads == 0, "started pre-canceled miss");
        Check(await Get() == 1, "wrong initial result");
        await Canceled(cache.GetAsync("A", stop.Token));
        Check(await Get() == 1, "canceled hit evicted result");
        cache.Invalidate("A");
    }
    else if (test == "prefix-cancel")
    {
        pending.SetResult(1);
        var first = Task.Factory.StartNew(() => cache.GetAsync("A", stop.Token), default,
            TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
        await entered.Task;
        try { stop.Cancel(); }
        finally { release.Set(); }
        await Canceled(first);
    }
    else if (test == "startup")
    {
        // Hold the synchronous prefix open until a different thread replaces this entry.
        pending.SetResult(1);
        var old = Task.Factory.StartNew(Get, default, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
        await entered.Task;
        await IndependentKey();
        Check(await old == 1 && await cache.GetAsync("B", default) == 9, "startup outcome");
    }
    else if (test == "reenter")
    {
        await Faulted(Get());
        await Faulted(await nested.Task);
        Check(await (await retry.Task) == 2, "reporter could not retry");
    }
    else
    {
        var first = cache.GetAsync("A", stop.Token);
        await entered.Task;
        var second = test is "abandoned" or "orphan" or "orphan-many" ? cache.GetAsync("A", other.Token) : Get();
        Check(!first.IsCompleted && !second.IsCompleted, "did not join pending load");
        if (test is "cancel" or "abandoned" or "orphan" or "orphan-many") await CancelWaits(first, second);
        else await FinishLoad(first, second);
    }

    int expected = test is "cancel" or "abandoned" or "prefix-cancel" ? 1 : 2;
    Check(await Get() == expected && loads == expected, "missed cache or duplicate load");
    Check(unrelated == (test is "startup" or "fault" ? 1 : 0), "unexpected unrelated load");
    Check(early == 0, "waiter completed before report");
    bool fault = test is "reenter" or "orphan" or "fault" or "fault-oce" or "stale-fault";
    if (multiple)
        Check(reports.Count == 2 && reports.Contains(("A", failure)) && reports.Contains(("A", extra)),
            "missing or duplicate fault report");
    else
        Check(fault ? reports.ToArray() is [("A", var error)] && error == failure : reports.IsEmpty,
            "incorrect fault reporting");

    void Hold(string callback)
    {
        Console.WriteLine($"{callback} entered");
        release.Wait();
    }

    async Task IndependentKey()
    {
        try
        {
            Check(await cache.GetAsync("B", default) == 9, "independent key");
            if (test != "startup") return;
            cache.Invalidate("A");
            Check(await Get() == 2, "replacement blocked or wrong");
        }
        finally { release.Set(); }
    }

    async Task CancelWaits(Task<int> first, Task<int> second)
    {
        stop.Cancel();
        await Canceled(first);
        Check(!second.IsCompleted, "canceling first affected second");
        if (test == "cancel")
        {
            var third = Get();
            pending.SetResult(1);
            Check(await second == 1 && await third == 1, "wait cancellation evicted load");
            return;
        }

        other.Cancel();
        await Canceled(second);
        Check(reports.IsEmpty, "reported a canceled wait");
        if (test is "orphan" or "orphan-many")
        {
            Console.WriteLine("abandoned load fault injected");
            pending.SetException(multiple ? [failure, extra] : new[] { failure });
            await reported.Task;
        }
        else pending.SetResult(1);
    }

    async Task FinishLoad(Task<int> first, Task<int> second)
    {
        Task<int>? fresh = null;
        if (test is "stale-success" or "stale-fault" or "stale-cancel")
        {
            cache.Invalidate("A");
            fresh = Get();
            Check(!first.IsCompleted && !second.IsCompleted, "invalidation ended old waits");
        }
        if (test == "stale-success")
        {
            Check(await fresh! == 2, "wrong fresh value");
            pending.SetResult(1);
            Check(await first == 1 && await second == 1, "lost old success");
        }
        else if (test is "canceled" or "stale-cancel")
        {
            pending.SetCanceled();
            await Canceled(first);
            await Canceled(second);
        }
        else
        {
            Check(test is "fault" or "fault-oce" or "stale-fault" or "multiple", "unknown schedule");
            witness = second;
            pending.SetException(multiple ? [failure, extra] : new[] { failure });
            if (test == "fault")
            {
                await Task.WhenAny(reported.Task, second);
                await IndependentKey();
            }
            await Faulted(first);
            await Faulted(second);
        }

        // Join while the replacement is pending to detect stale removal, then verify a hit.
        var next = Get();
        replacement.SetResult(2);
        if (fresh != null) Check(await fresh == 2, "lost replacement");
        Check(await next == 2, "failed to retire or removed replacement");
    }

    async Task Faulted(Task<int> task)
    {
        try { await task; }
        catch (Exception error) when (task.IsFaulted && (error == failure || multiple && error == extra))
        {
            if (multiple)
            {
                var errors = task.Exception!.InnerExceptions;
                Check(errors.Count == 2 && errors.Contains(failure) && errors.Contains(extra), "lost peer fault");
            }
            Check(reports.Count >= (multiple ? 2 : 1), "delivered failure before report");
            return;
        }
        throw new InvalidOperationException("lost fault");
    }

    static async Task Canceled(Task<int> task)
    {
        try { await task; }
        catch (OperationCanceledException) when (task.IsCanceled) { return; }
        throw new InvalidOperationException("lost cancellation");
    }

    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }
}
