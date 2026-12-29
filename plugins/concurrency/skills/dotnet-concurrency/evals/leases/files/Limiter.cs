public sealed class Limiter
{
    private readonly SemaphoreSlim slots = new(2, 2);

    public async Task A(Func<Task> use, CancellationToken stop)
    {
        await slots.WaitAsync(stop);
        try
        {
            stop.ThrowIfCancellationRequested();
            await use();
        }
        finally { slots.Release(); }
    }

    public async Task B(Func<Task> use, CancellationToken stop)
    {
        await slots.WaitAsync().WaitAsync(stop);
        try { await use(); }
        finally { slots.Release(); }
    }
}
