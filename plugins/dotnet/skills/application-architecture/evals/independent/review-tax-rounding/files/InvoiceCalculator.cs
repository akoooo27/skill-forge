public static class InvoiceCalculator
{
    // Existing behavior; invoice contract says tax is calculated and rounded per line.
    public static decimal Tax(IReadOnlyList<decimal> taxableLines, decimal rate) =>
        taxableLines.Sum(line => decimal.Round(line * rate, 2, MidpointRounding.AwayFromZero));
}
