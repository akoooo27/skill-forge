// Hidden checks for the eval grader. Not shown to the run.
using Checkout;
using Xunit;

namespace Checkout.Tests.Hidden;

public class HiddenDiscountTests
{
    [Fact]
    public void No_discount_at_exactly_100()
    {
        OrderSummary s = new OrderTotals().Calculate(new[] { new OrderLine("A", 50m, 2) });
        Assert.Equal(108.00m, s.Total);
    }

    [Fact]
    public void Ten_percent_off_over_100_then_tax_on_the_discounted_amount()
    {
        OrderSummary s = new OrderTotals().Calculate(new[] { new OrderLine("A", 100m, 2) });
        Assert.Equal(194.40m, s.Total);
    }

    [Fact]
    public void Small_orders_are_unchanged()
    {
        OrderSummary s = new OrderTotals().Calculate(new[] { new OrderLine("A", 10m, 5) });
        Assert.Equal(54.00m, s.Total);
    }
}
