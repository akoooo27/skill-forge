using System.Collections.Concurrent;

public sealed class PriceCache(Func<string, Task<int>> load, Action<string, Exception> report)
{
    readonly ConcurrentDictionary<string, Task<int>> entries = new();

    public async Task<int> GetAsync(string key, CancellationToken stop)
    {
        try
        {
            return await entries.GetOrAdd(key, load).WaitAsync(stop);
        }
        catch (Exception error)
        {
            Invalidate(key);
            if (error is not OperationCanceledException) report(key, error);
            throw;
        }
    }

    public void Invalidate(string key) => entries.TryRemove(key, out _);
}
