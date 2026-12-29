using System.Collections.Concurrent;

public sealed class Cache(Func<string, int> notify)
{
    readonly ConcurrentDictionary<string, Lazy<int>> entries = new();

    public int Ensure(string key) =>
        entries.GetOrAdd(key, k => new Lazy<int>(() => notify(k),
            LazyThreadSafetyMode.ExecutionAndPublication)).Value;
}
