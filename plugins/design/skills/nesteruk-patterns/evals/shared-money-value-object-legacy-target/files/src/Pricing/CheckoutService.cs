namespace Pricing;

/// <summary>Web shop checkout: prices a basket from the price list.</summary>
public sealed class CheckoutService
{
    private readonly PriceList _prices;

    public CheckoutService(PriceList prices) => _prices = prices;

    public (decimal Amount, string Currency) Price(IReadOnlyDictionary<string, int> basket)
    {
        var lines = basket
            .Select(item =>
            {
                (decimal amount, string currency) = _prices.PriceOf(item.Key);
                return (amount, currency, item.Value);
            })
            .ToList();
        return InvoiceTotals.Total(lines);
    }
}
