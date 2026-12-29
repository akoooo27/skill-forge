public sealed class PriceCache(Func<string, Task<int>> load, Action<string, Exception> report)
{
    readonly object gate = new();
    readonly Dictionary<string, TaskCompletionSource<int>> entries = new();

    public Task<int> GetAsync(string key, CancellationToken stop)
    {
        if (stop.IsCancellationRequested) return Task.FromCanceled<int>(stop);

        TaskCompletionSource<int> entry;
        bool start;
        lock (gate)
        {
            start = !entries.TryGetValue(key, out entry!);
            if (start)
                entries[key] = entry = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }
        // The caller can cancel while the loader is still in its synchronous prefix.
        var wait = entry.Task.WaitAsync(stop);
        if (start) _ = Fill(key, entry);
        return wait;
    }

    async Task Fill(string key, TaskCompletionSource<int> entry)
    {
        Task<int> result;
        try { result = load(key); }
        catch (Exception error) { result = Task.FromException<int>(error); }

        // Preserve the terminal state even for a faulted OperationCanceledException.
        await ((Task)result).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        if (!result.IsCompletedSuccessfully)
        {
            lock (gate)
                if (entries.GetValueOrDefault(key) == entry) entries.Remove(key);
            if (result.IsFaulted)
                foreach (Exception error in result.Exception!.InnerExceptions)
                    report(key, error);
        }
        entry.SetFromTask(result);
        if (result.IsFaulted) _ = entry.Task.Exception; // All waiters may have left.
    }

    public void Invalidate(string key)
    {
        lock (gate) entries.Remove(key);
    }
}
