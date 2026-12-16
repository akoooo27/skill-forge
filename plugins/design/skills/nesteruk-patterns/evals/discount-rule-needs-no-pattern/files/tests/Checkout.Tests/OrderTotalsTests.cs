using Checkout;

namespace Checkout.Tests;

public class OrderTotalsTests
{
    [Fact]
    public void Tax_is_eight_percent_of_the_subtotal()
    {
        var sut = new OrderTotals();

        OrderSummary summary = sut.Calculate([new OrderLine("BOOK", 20m, 2)]);

        Assert.Equal(40m, summary.Subtotal);
        Assert.Equal(3.20m, summary.Tax);
        Assert.Equal(43.20m, summary.Total);
    }

    [Fact]
    public void An_empty_order_costs_nothing()
    {
        var sut = new OrderTotals();

        OrderSummary summary = sut.Calculate([]);

        Assert.Equal(0m, summary.Total);
    }
}
