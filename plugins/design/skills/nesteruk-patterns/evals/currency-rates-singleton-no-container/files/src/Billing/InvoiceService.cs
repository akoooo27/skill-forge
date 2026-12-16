namespace Billing;

public sealed class InvoiceService
{
    private readonly CurrencyRates _rates = new();

    /// <summary>Sums invoice lines given in various currencies, converted to <paramref name="currency"/>.</summary>
    public decimal TotalIn(string currency, IEnumerable<(decimal Amount, string Currency)> lines) =>
        lines.Sum(line => _rates.Convert(line.Amount, line.Currency, currency));
}
