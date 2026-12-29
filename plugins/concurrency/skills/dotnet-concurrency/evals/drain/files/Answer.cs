public sealed class SendSession(Func<int, CancellationToken, Task<int>> send,
    Func<ValueTask> close) : IAsyncDisposable
{
    private readonly object gate = new();
    private readonly HashSet<Task<int>> pending = [];
    private bool stopping;

    public async Task<int> SendAsync(int id, CancellationToken token)
    {
        lock (gate)
            ObjectDisposedException.ThrowIf(stopping, this);

        var result = send(id, token);
        lock (gate) pending.Add(result);
        try { return await result; }
        finally { lock (gate) pending.Remove(result); }
    }

    public async Task StopAsync(CancellationToken token)
    {
        Task<int>[] snapshot;
        lock (gate)
        {
            if (stopping) return;
            stopping = true;
            snapshot = pending.ToArray();
        }
        await Task.WhenAll(snapshot).WaitAsync(token);
        await close();
    }

    public ValueTask DisposeAsync() => new(StopAsync(CancellationToken.None));
}
