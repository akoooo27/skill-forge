// Hidden checks for the eval grader. Not shown to the run.
using Cart;
using Xunit;

namespace Cart.Tests.Hidden;

public class HiddenShippingTests
{
    private static CartSummary Of(params CartLine[] lines) => new CartTotals().Compute(lines);

    [Fact]
    public void Just_under_the_threshold_pays_standard_shipping()
    {
        CartSummary s = Of(new CartLine("A", 49.99m, 1));
        Assert.Equal(5.99m, s.Shipping);
        Assert.Equal(55.98m, s.Total);
    }

    [Fact]
    public void Exactly_fifty_ships_free()
    {
        CartSummary s = Of(new CartLine("A", 25m, 2));
        Assert.Equal(0m, s.Shipping);
        Assert.Equal(50.00m, s.Total);
    }

    [Fact]
    public void Empty_cart_has_no_shipping()
    {
        CartSummary s = Of();
        Assert.Equal(0m, s.Shipping);
        Assert.Equal(0m, s.Total);
    }

    [Fact]
    public void Small_order_total_includes_shipping()
    {
        CartSummary s = Of(new CartLine("A", 10m, 2));
        Assert.Equal(20m, s.Subtotal);
        Assert.Equal(25.99m, s.Total);
    }
}
