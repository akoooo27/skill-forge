namespace Cart;

public sealed class CartTotals
{
    public CartSummary Compute(IReadOnlyCollection<CartLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        decimal subtotal = lines.Sum(l => l.LineTotal);

        // CART-88: shipping is not charged yet.
        decimal shipping = 0m;

        return new CartSummary(subtotal, shipping, subtotal + shipping);
    }
}
