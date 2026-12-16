using Cart;

namespace Cart.Tests;

public class CartTotalsTests
{
    [Fact]
    public void Subtotal_sums_line_totals()
    {
        CartSummary s = new CartTotals().Compute(new[] { new CartLine("A", 12.50m, 2), new CartLine("B", 3m, 1) });
        Assert.Equal(28.00m, s.Subtotal);
    }

    [Fact]
    public void Empty_cart_has_zero_subtotal()
    {
        CartSummary s = new CartTotals().Compute(Array.Empty<CartLine>());
        Assert.Equal(0m, s.Subtotal);
    }
}
