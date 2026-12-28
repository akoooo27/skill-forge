using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
[ShortRunJob]
public class AggregationBenchmarks
{
    private (bool Approved, int Cents)[] entries = null!;

    [GlobalSetup]
    public void Setup() => entries = Enumerable.Range(0, 256)
        .Select(i => (i % 3 == 0, (i - 80) * 175))
        .ToArray();

    [Benchmark(Baseline = true)]
    public (int Count, long Total) MaterializeAndSum()
    {
        var approved = entries.Where(entry => entry.Approved).ToArray();
        return (approved.Length, approved.Sum(entry => (long)entry.Cents));
    }

    [Benchmark]
    public (int Count, long Total) SinglePass()
    {
        int count = 0;
        long total = 0;
        foreach (var entry in entries)
        {
            if (!entry.Approved)
                continue;

            count++;
            total += entry.Cents;
        }

        return (count, total);
    }

    internal static void Verify()
    {
        var sample = new AggregationBenchmarks();
        sample.Setup();
        Check.Equal((86, 714_875L), sample.MaterializeAndSum());
        Check.Equal(sample.MaterializeAndSum(), sample.SinglePass());
        sample.entries = [];
        Check.Equal((0, 0L), sample.MaterializeAndSum());
        Check.Equal((0, 0L), sample.SinglePass());
        sample.entries = [(true, int.MaxValue), (false, int.MinValue), (true, int.MaxValue), (true, -1)];
        Check.Equal((3, 4_294_967_293L), sample.MaterializeAndSum());
        Check.Equal((3, 4_294_967_293L), sample.SinglePass());
    }
}
