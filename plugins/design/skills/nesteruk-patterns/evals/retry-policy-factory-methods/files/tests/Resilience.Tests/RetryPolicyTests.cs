using Resilience;

namespace Resilience.Tests;

public class RetryPolicyTests
{
    [Fact]
    public void Fixed_backoff_waits_the_same_time_before_every_retry()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(200), ClientDefaults.Inventory.DelayBefore(1));
        Assert.Equal(TimeSpan.FromMilliseconds(200), ClientDefaults.Inventory.DelayBefore(3));
    }

    [Fact]
    public void Linear_backoff_grows_by_the_increment()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(500), ClientDefaults.Search.DelayBefore(2));
    }

    [Fact]
    public void Exponential_backoff_doubles_up_to_the_cap()
    {
        RetryPolicy payments = ClientDefaults.Payments;

        Assert.Equal(TimeSpan.FromMilliseconds(100), payments.DelayBefore(1));
        Assert.Equal(TimeSpan.FromMilliseconds(800), payments.DelayBefore(4));
    }

    [Fact]
    public void There_is_no_retry_after_the_last_attempt()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ClientDefaults.Search.DelayBefore(3));
    }
}
