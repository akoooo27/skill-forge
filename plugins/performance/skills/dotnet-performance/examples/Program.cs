using BenchmarkDotNet.Running;

if (args is [] or ["check"])
{
    LookupBenchmarks.Verify();
    AggregationBenchmarks.Verify();
    ParseBenchmarks.Verify();
    StructBenchmarks.Verify();
    await AsyncBenchmarks.VerifyAsync();
    await FileProbe.VerifyAsync();
    Console.WriteLine("All six scenarios passed their correctness checks.");
    return 0;
}

var summaries = BenchmarkSwitcher.FromAssembly(typeof(LookupBenchmarks).Assembly).Run(args).ToArray();
if (summaries.Length == 0)
{
    if (args.Any(arg => arg is "--list" or "--help" or "-h" or "--version"))
        return 0;

    Console.Error.WriteLine("No benchmarks ran. Check the arguments and filter.");
    return 1;
}
return summaries.Any(summary => summary.HasCriticalValidationErrors || summary.Reports.Length == 0 ||
    summary.Reports.Any(report => !report.Success)) ? 1 : 0;

internal static class Check
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"Expected {expected}, got {actual}.");
    }

    public static async Task ThrowsAsync<T>(Func<Task> operation) where T : Exception
    {
        try
        {
            await operation();
        }
        catch (T)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(T).Name}.");
    }
}
