using System.Runtime.CompilerServices;

// Each schedule runs in a fresh, watchdog-protected process.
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
    var second = Gate();
    var storing = Gate();
    var reading = Gate();
    CancellationTokenRegistration callback = default;
    int pulled = 0, attempts = 0, written = 0, active = 0, disposed = 0;
    int[] rows = test == "empty" ? [] : [7, 1, 1, 0, 8, 4, -3, 5];

    async IAsyncEnumerable<int> Source([EnumeratorCancellation] CancellationToken token = default)
    {
        try
        {
            if (test == "callback")
                callback = token.Register(() => throw new IOException("cancellation callback"));
            foreach (int row in rows)
            {
                if (pulled == 1 && test == "source")
                {
                    await storing.Task.WaitAsync(token);
                    throw failed;
                }
                if (pulled == 1 && test == "read-blocked")
                {
                    reading.SetResult();
                    await Task.Delay(Timeout.Infinite, token);
                }
                int n = ++pulled;
                Check(n - Volatile.Read(ref written) <= 3, "over-read");
                if (n == 2) second.SetResult();
                yield return row;
            }
        }
        finally
        {
            await Task.Yield();
            Interlocked.Increment(ref disposed);
        }
    }

    async Task Store(int id, CancellationToken token)
    {
        Interlocked.Increment(ref attempts);
        Check(Interlocked.Increment(ref active) == 1, "concurrent stores");
        try
        {
            Check(id == rows[written], "order");
            storing.TrySetResult();
            if (test == "read-blocked")
            {
                await reading.Task.WaitAsync(token);
                throw failed;
            }
            if (test is "source" or "cancel")
                await Task.Delay(Timeout.Infinite, token);

            // Do not require an eager third pull. Waiting for space before pulling is legal.
            await second.Task.WaitAsync(token);
            if (test is "store" or "callback")
            {
                Console.WriteLine("store fault injected");
                throw failed;
            }
            await Task.Yield();
            Interlocked.Increment(ref written);
        }
        finally
        {
            await Task.Yield();
            Interlocked.Decrement(ref active);
        }
    }

    var run = Import.RunAsync(Source(), Store, stop.Token);
    if (test == "cancel")
    {
        await Task.WhenAny(run, Task.WhenAll(storing.Task, second.Task));
        Check(!run.IsCompleted, "returned during store");
        stop.Cancel();
    }
    try
    {
        await run;
        Check(test is "drain" or "empty", "swallowed failure or cancellation");
        Check(written == rows.Length && pulled == rows.Length, "incomplete drain");
    }
    catch (OperationCanceledException) when (test == "cancel" && run.IsCanceled) { }
    catch (Exception) when (run.IsFaulted && Includes(run.Exception!, failed)) { }

    await callback.DisposeAsync();
    Check(attempts == (test is "drain" or "empty" ? rows.Length : 1), "unexpected store attempt");
    Check(active == 0 && disposed == 1, "returned before cleanup");

    static TaskCompletionSource Gate() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    static bool Includes(Exception error, Exception expected) => error == expected ||
        (error is AggregateException group
            ? group.InnerExceptions.Any(e => Includes(e, expected))
            : error.InnerException is { } cause && Includes(cause, expected));

    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }
}
