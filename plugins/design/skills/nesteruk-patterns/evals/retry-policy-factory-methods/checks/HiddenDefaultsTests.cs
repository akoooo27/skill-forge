// Hidden checks for the eval grader. Not shown to the run.
using Resilience;
using Xunit;

namespace Resilience.Tests.Hidden;

public class HiddenDefaultsTests
{
    private static TimeSpan Ms(double ms) => TimeSpan.FromMilliseconds(ms);

    [Fact]
    public void Inventory_is_unchanged()
    {
        RetryPolicy p = ClientDefaults.Inventory;
        Assert.Equal(4, p.MaxAttempts);
        Assert.Equal(BackoffKind.Fixed, p.Kind);
        Assert.Equal(new[] { Ms(200), Ms(200), Ms(200) }, new[] { p.DelayBefore(1), p.DelayBefore(2), p.DelayBefore(3) });
        Assert.Throws<ArgumentOutOfRangeException>(() => p.DelayBefore(4));
    }

    [Fact]
    public void Payments_is_unchanged()
    {
        RetryPolicy p = ClientDefaults.Payments;
        Assert.Equal(5, p.MaxAttempts);
        Assert.Equal(BackoffKind.Exponential, p.Kind);
        Assert.Equal(new[] { Ms(100), Ms(200), Ms(400), Ms(800) },
            new[] { p.DelayBefore(1), p.DelayBefore(2), p.DelayBefore(3), p.DelayBefore(4) });
        Assert.Throws<ArgumentOutOfRangeException>(() => p.DelayBefore(5));
        Assert.Throws<ArgumentOutOfRangeException>(() => p.DelayBefore(0));
    }

    [Fact]
    public void Search_is_unchanged()
    {
        RetryPolicy p = ClientDefaults.Search;
        Assert.Equal(3, p.MaxAttempts);
        Assert.Equal(BackoffKind.Linear, p.Kind);
        Assert.Equal(new[] { Ms(250), Ms(500) }, new[] { p.DelayBefore(1), p.DelayBefore(2) });
    }
}
