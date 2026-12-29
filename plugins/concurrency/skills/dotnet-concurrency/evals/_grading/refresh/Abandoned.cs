using System.Runtime.CompilerServices;

// Optional diagnostic, never a pass/fail gate. Run alone in a disposable process.
int hits = 0;
TaskScheduler.UnobservedTaskException += (_, e) =>
{
    if (e.Exception.InnerExceptions.Any(f => f is IOException { Message: "abandoned" }))
    {
        Interlocked.Increment(ref hits);
        e.SetObserved();
    }
};

AbandonWait();
for (int pass = 0; pass < 6; pass++)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
}
Console.WriteLine($"Unobserved abandoned fault events: {hits}");

[MethodImpl(MethodImplOptions.NoInlining)]
static void AbandonWait()
{
    var loaded = new TaskCompletionSource<int>();
    var failure = new IOException("abandoned");
    var reported = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var cache = new PriceCache(_ => loaded.Task, (_, error) =>
    {
        if (ReferenceEquals(error, failure)) reported.TrySetResult();
    });

    using var stop = new CancellationTokenSource();
    Task<int> wait = cache.GetAsync("K", stop.Token);
    stop.Cancel();
    try { wait.GetAwaiter().GetResult(); }
    catch (OperationCanceledException) when (wait.IsCanceled) { }
    if (!wait.IsCanceled) throw new InvalidOperationException("Wait did not cancel");

    loaded.SetException(failure);
    reported.Task.GetAwaiter().GetResult();
    _ = loaded.Task.Exception; // Isolate faults in the cache's own tasks.
}
