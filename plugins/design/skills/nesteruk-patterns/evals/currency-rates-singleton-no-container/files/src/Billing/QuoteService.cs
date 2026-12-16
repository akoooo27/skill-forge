namespace Billing;

public sealed class QuoteService
{
    private readonly CurrencyRates _rates = new();

    /// <summary>Price in <paramref name="currency"/> for a USD list price plus a margin in percent.</summary>
    public decimal Quote(decimal usdListPrice, string currency, decimal marginPercent) =>
        _rates.Convert(usdListPrice * (1 + marginPercent / 100m), "USD", currency);
}
