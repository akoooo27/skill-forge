static partial class Lab
{
    static async Task PartialStartup()
    {
        var startup = new FormatException();
        var callback = new InvalidOperationException();
        var cleanup = new IOException();
        var cleaning = Gate();
        var finish = Gate();

        async Task First(CancellationToken token)
        {
            using var registration = token.Register(() => throw callback);
            try { await Task.Delay(Timeout.Infinite, token); }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                cleaning.SetResult();
                await finish.Task;
                throw cleanup;
            }
        }

        Task batch = StartAndJoin([First, _ => throw startup]);
        await cleaning.Task;
        Check(!batch.IsCompleted);
        finish.SetResult();
        var report = await Expect<AggregateException>(batch);
        Check(report.InnerExceptions.Count == 3);
        Check(report.InnerExceptions.ToHashSet().SetEquals([startup, callback, cleanup]));
    }

    // Fixed finite group. Only a synchronous startup error aborts siblings here.
    static async Task StartAndJoin(Func<CancellationToken, Task>[] factories)
    {
        using var stop = new CancellationTokenSource();
        var started = new List<Task>(factories.Length);
        var errors = new List<Exception>();
        try
        {
            foreach (var start in factories) started.Add(start(stop.Token));
        }
        catch (Exception startup)
        {
            errors.Add(startup);
            try { stop.Cancel(); }
            catch (AggregateException callbacks) { errors.AddRange(callbacks.InnerExceptions); }
        }

        Task joined = Task.WhenAll(started);
        try { await joined; }
        catch
        {
            if (joined.Exception is { } faults) errors.AddRange(faults.InnerExceptions);
            else if (errors.Count == 0) throw; // Cancellation alone stays cancellation.
        }
        if (errors.Count > 0) throw new AggregateException(errors);
    }

    static async Task ConcurrentFaults()
    {
        var left = Gate();
        var right = Gate();
        var first = new IOException();
        var second = new FormatException();
        Task all = Task.WhenAll(left.Task, right.Task, Task.FromCanceled(new CancellationToken(true)));
        left.SetException(first);
        Check(!all.IsCompleted);
        right.SetException(second);

        var thrown = await Expect<Exception>(all);
        Check(thrown == first || thrown == second);
        Check(all.IsFaulted && all.Exception!.InnerExceptions.Count == 2);
        Check(all.Exception!.InnerExceptions.ToHashSet().SetEquals([first, second]));
    }

    static async Task WaitTimeout()
    {
        int writes = 0;
        var resume = Gate();
        async Task Save()
        {
            await resume.Task;
            writes++;
        }

        Task operation = Save();
        await Expect<TimeoutException>(operation.WaitAsync(TimeSpan.Zero));
        Check(!operation.IsCompleted && writes == 0);
        // Here the owner permits a late effect and keeps the task until it settles.
        resume.SetResult();
        await operation;
        Check(writes == 1);
    }

    static async Task LateCancellation()
    {
        static async Task Submit(bool checkAfterCommit, bool cancelBefore)
        {
            using var caller = new CancellationTokenSource();
            var reply = Gate();
            int committed = 0;
            async Task<int> Write(CancellationToken token)
            {
                token.ThrowIfCancellationRequested();
                int receipt = ++committed;
                await reply.Task;
                if (checkAfterCommit) token.ThrowIfCancellationRequested();
                return receipt;
            }

            if (cancelBefore) caller.Cancel();
            Task<int> result = Write(caller.Token);
            Check(committed == (cancelBefore ? 0 : 1));
            caller.Cancel();
            reply.SetResult();
            if (cancelBefore || checkAfterCommit)
            {
                await Expect<OperationCanceledException>(result);
                Check(result.IsCanceled);
            }
            else Check(await result == 1);
            Check(committed == (cancelBefore ? 0 : 1));
        }

        await Submit(checkAfterCommit: true, cancelBefore: false);
        await Submit(checkAfterCommit: false, cancelBefore: true);
        await Submit(checkAfterCommit: false, cancelBefore: false);
    }

    static async Task EarlyDisposal()
    {
        static async Task Write(bool disposeEarly)
        {
            using var stream = new MemoryStream();
            var resume = Gate();
            async Task Append()
            {
                await resume.Task;
                stream.WriteByte(7);
            }

            Task pending = Append();
            if (disposeEarly) stream.Dispose();
            resume.SetResult();
            await pending;
            Check(!disposeEarly && stream.Length == 1);
        }

        await Expect<ObjectDisposedException>(Write(disposeEarly: true));
        await Write(disposeEarly: false);
    }

    static async Task TaskOutcomes()
    {
        static Task Factory(Exception error) => throw error;
        static async Task AsyncFactory(Exception? error)
        {
            if (error != null) throw error;
            await Task.CompletedTask;
        }

        var failure = new FormatException();
        bool threw = false;
        try { _ = Factory(failure); }
        catch (FormatException error) when (error == failure) { threw = true; }
        Check(threw);

        Task operation = AsyncFactory(failure);
        Check(operation.IsFaulted && await Expect<FormatException>(operation) == failure);

        using var other = new CancellationTokenSource();
        other.Cancel();
        Task cancelled = AsyncFactory(new OperationCanceledException(other.Token));
        await Expect<OperationCanceledException>(cancelled);
        Check(cancelled.IsCanceled);

        using var owner = new CancellationTokenSource();
        void Stop()
        {
            owner.Cancel();
            throw new OperationCanceledException(other.Token);
        }

        Task faulted = Task.Run((Action)Stop, owner.Token);
        var observed = await Expect<OperationCanceledException>(faulted);
        Check(observed.CancellationToken == other.Token && faulted.IsFaulted);
    }

    static async Task TaskRelay()
    {
        static async Task<int> Wrap(Task<int> input) => await input;

        var error = new OperationCanceledException();
        var source = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var relay = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> wrapped = Wrap(source.Task);
        using var departing = new CancellationTokenSource();
        Task<int> wait = relay.Task.WaitAsync(departing.Token);
        departing.Cancel();
        await Expect<OperationCanceledException>(wait);
        Check(wait.IsCanceled && !relay.Task.IsCompleted);

        source.SetException(error);
        await Expect<OperationCanceledException>(wrapped);
        Check(source.Task.IsFaulted && wrapped.IsCanceled);

        // Only valid after the input reaches a terminal state (.NET 9+).
        relay.SetFromTask(source.Task);
        Check(await Expect<OperationCanceledException>(relay.Task) == error);
        Check(relay.Task.IsFaulted && relay.Task.Exception!.InnerException == error);
    }
}
