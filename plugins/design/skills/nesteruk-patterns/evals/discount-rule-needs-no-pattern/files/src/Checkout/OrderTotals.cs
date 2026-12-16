namespace Checkout;

public sealed record OrderSummary(decimal Subtotal, decimal Tax, decimal Total);

public sealed class OrderTotals
{
    private const decimal TaxRate = 0.08m;

    public OrderSummary Calculate(IReadOnlyCollection<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        decimal subtotal = lines.Sum(line => line.Total);
        decimal tax = Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
        return new OrderSummary(subtotal, tax, subtotal + tax);
    }
}
