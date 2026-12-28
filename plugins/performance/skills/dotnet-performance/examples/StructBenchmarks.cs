using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
[ShortRunJob]
public class StructBenchmarks
{
    private Sample reading;

    [GlobalSetup]
    public void Setup() => reading = new Sample(531, -290, 103, 305, 501, 609, 709, 805);

    [Benchmark(Baseline = true)]
    public long ByValue() => ReadValue(reading);

    [Benchmark]
    public long ByReadonlyReference() => ReadReference(in reading);

    [Benchmark]
    public long ThroughObject() => ReadObject(reading);

    // Hold the call boundary fixed to show the calling convention and boxing costs.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long ReadValue(Sample sample) => sample.Total;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long ReadReference(in Sample sample) => sample.Total;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long ReadObject(object sample) => ((Sample)sample).Total;

    private readonly record struct Sample(long A, long B, long C, long D, long E, long F, long G, long H)
    {
        public long Total => A + B + C + D + E + F + G + H;
    }

    internal static void Verify()
    {
        var sample = new StructBenchmarks();
        Check.Equal(0L, sample.ByValue());
        Check.Equal(0L, sample.ByReadonlyReference());
        Check.Equal(0L, sample.ThroughObject());
        sample.Setup();
        Check.Equal(3273L, sample.ByValue());
        Check.Equal(3273L, sample.ByReadonlyReference());
        Check.Equal(3273L, sample.ThroughObject());
    }
}
