using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
[ShortRunJob]
public class LookupBenchmarks
{
    private (int Code, int Capacity)[] depots = null!;
    private Dictionary<int, int> capacities = null!;
    private int[] requests = null!;

    [Params(16, 1024)]
    public int DepotCount { get; set; }

    [Params(4, 32)]
    public int LookupCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        depots = Enumerable.Range(0, DepotCount).Select(i => (i * 2, i + 10)).ToArray();
        capacities = depots.ToDictionary(depot => depot.Code, depot => depot.Capacity);

        var random = new Random(49);
        requests = Enumerable.Range(0, LookupCount)
            .Select(i => random.Next(DepotCount) * 2 + (i % 4 == 0 ? 1 : 0))
            .ToArray();
    }

    [Benchmark(Baseline = true)]
    public long ScanPerRequest()
    {
        long total = 0;
        foreach (int code in requests)
        {
            foreach (var depot in depots)
            {
                if (depot.Code != code)
                    continue;

                total += depot.Capacity;
                break;
            }
        }

        return total;
    }

    [Benchmark]
    public long LookupPerRequest() => Lookup(capacities);

    [Benchmark]
    public long BuildAndLookup() => Lookup(depots.ToDictionary(depot => depot.Code, depot => depot.Capacity));

    private long Lookup(Dictionary<int, int> capacities)
    {
        long total = 0;
        foreach (int code in requests)
        {
            if (capacities.TryGetValue(code, out var capacity))
                total += capacity;
        }

        return total;
    }

    internal static void Verify()
    {
        var sample = new LookupBenchmarks
        {
            depots = [(0, 10), (6, 28)],
            capacities = new Dictionary<int, int> { [0] = 10, [6] = 28 },
            requests = [0, 3, 6, 6, 9]
        };
        Check.Equal(66L, sample.ScanPerRequest());
        Check.Equal(66L, sample.LookupPerRequest());
        Check.Equal(66L, sample.BuildAndLookup());
        sample.requests = [];
        Check.Equal(0L, sample.ScanPerRequest());
        Check.Equal(0L, sample.LookupPerRequest());
        Check.Equal(0L, sample.BuildAndLookup());

        foreach (int lookups in new[] { 4, 32 })
        foreach (int count in new[] { 0, 16, 1024 })
        {
            sample.LookupCount = lookups;
            sample.DepotCount = count;
            sample.Setup();
            if (count == 0)
                Check.Equal(0L, sample.ScanPerRequest());
            Check.Equal(sample.ScanPerRequest(), sample.LookupPerRequest());
            Check.Equal(sample.ScanPerRequest(), sample.BuildAndLookup());
        }
    }
}
