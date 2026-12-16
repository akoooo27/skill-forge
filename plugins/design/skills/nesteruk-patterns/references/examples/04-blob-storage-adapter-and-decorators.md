# Example 4: Adapter plus Decorators (blob storage)

**Request.** "Our code depends on `IBlobStore`. We have to use the vendor's `CloudBucketClient` (sealed, byte arrays, its own exceptions). Also add an in-memory cache for reads and timing metrics. Don't touch the vendor folder."

**Gate.** Present forces: an interface mismatch with a class we can't change, and two cross-cutting additions. **Passes.**

**Symptoms.** "Third-party class whose interface does not match" → Adapter. "Add caching/metrics around an interface; several stackable enhancements" → Decorator.

**Neighbours (neighbours.md §5, §3).**
- The vendor wrapper implements a **different** interface from the vendor class → Adapter ("adapts the interface you have to the interface you need", ch7, p. 157).
- Caching and metrics implement the **same** `IBlobStore` and are meant to be stacked → Decorators (composability, ch10 Summary, p. 202).
- Why not Proxy? A caching wrapper with the same API could be read as a proxy (ch13, p. 227). The skill picks Decorator because there are two stackable enhancements; say that this is the skill's reading.
- Not a Façade: there is one component, and the point is the target interface, not fewer entry points.

```csharp
using System.Collections.Concurrent;
using System.Diagnostics;

// Vendor code (do not edit).
public sealed class CloudBucketClient
{
    public byte[] Fetch(string bucket, string key) => Array.Empty<byte>();
}

public interface IBlobStore
{
    Task<byte[]> ReadAsync(string key);
}

// Adapter: the interface we have -> the interface we need.
public sealed class CloudBucketBlobStore : IBlobStore
{
    private readonly CloudBucketClient _client;
    private readonly string _bucket;

    public CloudBucketBlobStore(CloudBucketClient client, string bucket)
    {
        _client = client;
        _bucket = bucket;
    }

    public Task<byte[]> ReadAsync(string key) => Task.FromResult(_client.Fetch(_bucket, key));
}

// Decorators: same interface, stackable in any order.
public sealed class CachingBlobStore : IBlobStore
{
    private readonly IBlobStore _inner;
    private readonly ConcurrentDictionary<string, byte[]> _cache = new();

    public CachingBlobStore(IBlobStore inner) => _inner = inner;

    public async Task<byte[]> ReadAsync(string key)
    {
        if (_cache.TryGetValue(key, out byte[]? hit))
        {
            return hit;
        }

        byte[] data = await _inner.ReadAsync(key);
        _cache[key] = data;
        return data;
    }
}

public sealed class TimedBlobStore : IBlobStore
{
    private readonly IBlobStore _inner;
    private readonly Action<string, TimeSpan> _record;

    public TimedBlobStore(IBlobStore inner, Action<string, TimeSpan> record)
    {
        _inner = inner;
        _record = record;
    }

    public async Task<byte[]> ReadAsync(string key)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            return await _inner.ReadAsync(key);
        }
        finally
        {
            _record(key, watch.Elapsed);
        }
    }
}

public static class BlobStoreComposition
{
    public static IBlobStore Create(CloudBucketClient client, Action<string, TimeSpan> record) =>
        new TimedBlobStore(new CachingBlobStore(new CloudBucketBlobStore(client, "media")), record);
}
```

**Report excerpt.** "Adapter (ch7, p. 157) for the vendor client; Decorators (ch10, pp. 191–193, 202) for caching and timing. Order matters: timing outside caching measures what callers experience. Vendor folder untouched."
