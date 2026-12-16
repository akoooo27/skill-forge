namespace Billing;

/// <summary>
/// Client for the bank's rate feed. Every call downloads the whole rate table: slow, and the bank
/// rate-limits us. (Stubbed here with fixed rates; DownloadCount stands in for the request log.)
/// </summary>
public static class RateFeed
{
    private static int _downloads;

    public static int DownloadCount => Volatile.Read(ref _downloads);

    public static IReadOnlyDictionary<string, decimal> DownloadUsdRates()
    {
        Interlocked.Increment(ref _downloads);
        return new Dictionary<string, decimal>
        {
            ["USD"] = 1m,
            ["EUR"] = 0.92m,
            ["GBP"] = 0.79m,
            ["JPY"] = 151m,
        };
    }
}
