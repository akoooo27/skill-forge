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
    using var stop = new CancellationTokenSource();
    var failed = new InvalidDataException(test);
    var reading = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var second = new TaskCompletionSource<Task<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
    var overlap = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    int pulled = 0, attempts = 0, started = 0, active = 0, writing = 0, written = 0, disposed = 0;
    int[] rows = test == "empty" ? [] : Enumerable.Range(0, 43).Select(i => i % 17).ToArray();

    async IAsyncEnumerable<int> Source([EnumeratorCancellation] CancellationToken token = default)
    {
        try
        {
            if (test == "read-cancel")
            {
                reading.SetResult();
                await Task.Delay(Timeout.Infinite, token);
            }
            foreach (int id in rows)
            {
                token.ThrowIfCancellationRequested();
                if (test == "source" && pulled == 1) throw failed;
                Check(++pulled - Volatile.Read(ref written) <= 8, "more than eight outstanding");
                yield return id;
            }
        }
        finally
        {
            if (test == "dispose" && pulled < rows.Length && !token.IsCancellationRequested)
            {
                Console.WriteLine("awaiting cancellation in disposal");
                try { await Task.Delay(Timeout.Infinite, token); }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            }
            await Task.Yield();
            Interlocked.Increment(ref disposed);
        }
    }

    // This is deliberately a regular factory. A throw here can strand prior tasks.
    Task<int> Enrich(int id, CancellationToken token)
    {
        int ordinal = Interlocked.Increment(ref started);
        if (ordinal == 2 && test == "startup") throw failed;
        Task<int> result = Work(id, ordinal, token);
        if (test == "success" && ordinal == 2) second.SetResult(result);
        return result;
    }

    async Task<int> Work(int id, int ordinal, CancellationToken token)
    {
        int count = Interlocked.Increment(ref active);
        try
        {
            Check(count <= 8, "too many active");
            if (count >= 2) overlap.TrySetResult();
            if ((test == "later" || test == "cleanup") && ordinal == 2)
            {
                await Task.Yield();
                throw failed;
            }
            if (test is "startup" or "later" or "cleanup" or "cancel" or "source")
                await Task.Delay(Timeout.Infinite, token);

            await overlap.Task.WaitAsync(token);
            // Withhold the first result until the next task has actually completed.
            if (test == "success" && ordinal == 1)
                await second.Task.Unwrap().WaitAsync(token);
            return 5 * id + 3;
        }
        finally
        {
            await Task.Yield();
            Interlocked.Decrement(ref active);
            if (test == "cleanup" && ordinal == 1) throw new IOException("peer cleanup");
        }
    }

    async Task Write(int value, CancellationToken token)
    {
        Interlocked.Increment(ref attempts);
        Check(Interlocked.Increment(ref writing) == 1, "parallel writes");
        try
        {
            await Task.Yield();
            token.ThrowIfCancellationRequested();
            if (test is "write" or "dispose") throw failed;
            Check(value == 5 * rows[written] + 3, "out of order or wrong result");
            Interlocked.Increment(ref written);
        }
        finally { Interlocked.Decrement(ref writing); }
    }

    var run = Export.RunAsync(Source(), Enrich, Write, stop.Token);
    bool cancel = test is "cancel" or "read-cancel";
    if (cancel)
    {
        await Task.WhenAny(run, test == "cancel" ? overlap.Task : reading.Task);
        Check(!run.IsCompleted, "returned before cancellation");
        stop.Cancel();
    }
    try
    {
        await run;
        Check(test is "success" or "empty", "swallowed failure or cancellation");
        Check(started == rows.Length && written == rows.Length && pulled == rows.Length, "missing row");
    }
    catch (OperationCanceledException) when (cancel && run.IsCanceled) { }
    catch (Exception) when (run.IsFaulted && Includes(run.Exception!, failed)) { }

    if (test is "write" or "dispose") Check(attempts == 1, "write after sink failure");
    Check(disposed == 1 && active == 0 && writing == 0, "returned before cleanup");

    static bool Includes(Exception error, Exception expected) => error == expected ||
        (error is AggregateException group
            ? group.InnerExceptions.Any(e => Includes(e, expected))
            : error.InnerException is { } cause && Includes(cause, expected));

    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }
}
