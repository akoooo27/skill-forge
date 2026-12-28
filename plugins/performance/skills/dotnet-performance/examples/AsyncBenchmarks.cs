using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
[ShortRunJob]
public class AsyncBenchmarks
{
    private const int CachedCents = 1_650;
    private readonly PriceReader reader = new(CachedCents, _ => throw new InvalidOperationException("Expected a hit."));

    [Benchmark(Baseline = true)]
    public int TaskFromResult() => reader.ReadTaskAsync(cacheHit: true, default).GetAwaiter().GetResult();

    [Benchmark]
    public int InlineValueTask() => reader.ReadValueTaskAsync(cacheHit: true, default).GetAwaiter().GetResult();

    [Benchmark]
    public int ReuseCompletedTask() => reader.ReadCachedTaskAsync(cacheHit: true, default).GetAwaiter().GetResult();

    private sealed class PriceReader(int cachedCents, Func<CancellationToken, Task<int>> fetchAsync)
    {
        private readonly Task<int> cachedTask = Task.FromResult(cachedCents);

        public Task<int> ReadTaskAsync(bool cacheHit, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled<int>(cancellationToken);

            return cacheHit ? Task.FromResult(cachedCents) : fetchAsync(cancellationToken);
        }

        public ValueTask<int> ReadValueTaskAsync(bool cacheHit, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return ValueTask.FromCanceled<int>(cancellationToken);

            return cacheHit
                ? ValueTask.FromResult(cachedCents)
                : new ValueTask<int>(fetchAsync(cancellationToken));
        }

        public Task<int> ReadCachedTaskAsync(bool cacheHit, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled<int>(cancellationToken);

            return cacheHit ? cachedTask : fetchAsync(cancellationToken);
        }
    }

    internal static async Task VerifyAsync()
    {
        var benchmarks = new AsyncBenchmarks();
        Check.Equal(CachedCents, benchmarks.TaskFromResult());
        Check.Equal(CachedCents, benchmarks.InlineValueTask());
        Check.Equal(CachedCents, benchmarks.ReuseCompletedTask());

        Func<PriceReader, bool, CancellationToken, ValueTask<int>>[] variants =
        [
            (reader, hit, token) => new(reader.ReadTaskAsync(hit, token)),
            (reader, hit, token) => reader.ReadValueTaskAsync(hit, token),
            (reader, hit, token) => new(reader.ReadCachedTaskAsync(hit, token))
        ];

        foreach (var read in variants)
        {
            var completion = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var sample = new PriceReader(CachedCents, token => completion.Task.WaitAsync(token));
            using var cancellation = new CancellationTokenSource();
            var canceled = read(sample, false, cancellation.Token);
            var fetched = read(sample, false, default);
            Check.Equal(false, fetched.IsCompleted);
            cancellation.Cancel();
            await Check.ThrowsAsync<OperationCanceledException>(async () => await canceled);
            await Check.ThrowsAsync<OperationCanceledException>(async () => await read(sample, true, cancellation.Token));
            completion.SetResult(2_711);
            Check.Equal(2_711, await fetched);
            Check.Equal(CachedCents, await read(sample, true, default));

            sample = new PriceReader(CachedCents, _ => Task.FromException<int>(new IOException("Fetch failed.")));
            await Check.ThrowsAsync<IOException>(async () => await read(sample, false, default));
        }
    }
}
