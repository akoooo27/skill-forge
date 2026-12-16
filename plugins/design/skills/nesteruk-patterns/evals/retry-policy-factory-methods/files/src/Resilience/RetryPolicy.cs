namespace Resilience;

/// <summary>How long to wait before each retry attempt.</summary>
public sealed class RetryPolicy
{
    /// <param name="maxAttempts">Total attempts including the first one.</param>
    /// <param name="a">Fixed: the delay. Linear: the increment added per attempt. Exponential: the initial delay.</param>
    /// <param name="kind">The backoff kind.</param>
    /// <param name="b">Linear: ignored. Exponential: multiplier (e.g. 2.0). Fixed: ignored.</param>
    /// <param name="cap">Exponential only: the longest delay allowed. Ignored otherwise.</param>
    public RetryPolicy(int maxAttempts, TimeSpan a, BackoffKind kind, double b = 0, TimeSpan? cap = null)
    {
        if (maxAttempts < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        }

        if (kind == BackoffKind.Exponential && b <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(b), "Exponential backoff needs a multiplier above 1.");
        }

        MaxAttempts = maxAttempts;
        Kind = kind;
        _a = a;
        _b = b;
        _cap = cap ?? TimeSpan.MaxValue;
    }

    private readonly TimeSpan _a;
    private readonly double _b;
    private readonly TimeSpan _cap;

    public int MaxAttempts { get; }

    public BackoffKind Kind { get; }

    /// <summary>Delay before retry number <paramref name="retry"/> (1-based).</summary>
    public TimeSpan DelayBefore(int retry)
    {
        if (retry < 1 || retry >= MaxAttempts)
        {
            throw new ArgumentOutOfRangeException(nameof(retry));
        }

        switch (Kind)
        {
            case BackoffKind.Fixed:
                return _a;
            case BackoffKind.Linear:
                return TimeSpan.FromTicks(_a.Ticks * retry);
            case BackoffKind.Exponential:
                double ticks = _a.Ticks * Math.Pow(_b, retry - 1);
                return ticks >= _cap.Ticks ? _cap : TimeSpan.FromTicks((long)ticks);
            default:
                throw new InvalidOperationException();
        }
    }
}
