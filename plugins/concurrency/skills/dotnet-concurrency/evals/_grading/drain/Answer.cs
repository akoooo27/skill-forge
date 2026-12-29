public sealed class SendSession(Func<int, CancellationToken, Task<int>> send,
    Func<ValueTask> close) : IAsyncDisposable
{
    private readonly object gate = new();
    private readonly TaskCompletionSource drained = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int active;
    private Task? shutdown;

    public Task<int> SendAsync(int id, CancellationToken token)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(shutdown is not null, this);
            active++;
        }

        Task<int> operation;
        try { operation = send(id, token); }
        catch (Exception error) { operation = Task.FromException<int>(error); }

        // The caller gets the original outcome. Shutdown only needs settlement.
        _ = RetireAsync(operation);
        return operation;
    }

    private async Task RetireAsync(Task operation)
    {
        await operation.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        bool last;
        lock (gate)
            last = --active == 0 && shutdown is not null;
        if (last) drained.SetResult();
    }

    public Task StopAsync(CancellationToken token)
    {
        Task wait;
        bool idle;
        lock (gate)
        {
            idle = shutdown is null && active == 0;
            // No callback can start until we publish the task and signal drain.
            if (shutdown is null)
            {
                shutdown = drained.Task.ContinueWith(
                    _ => close().AsTask(), CancellationToken.None,
                    TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
                _ = ObserveCloseAsync(shutdown);
            }
            wait = shutdown;
        }
        if (idle) drained.SetResult();
        return wait.WaitAsync(token);
    }

    // The session retains the original task for replay even if all waits cancel.
    private static async Task ObserveCloseAsync(Task completion) =>
        await completion.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

    public ValueTask DisposeAsync() => new(StopAsync(CancellationToken.None));
}
