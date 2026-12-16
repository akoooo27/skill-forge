namespace Billing;

/// <summary>Today's exchange rates, downloaded once when the object is created.</summary>
public sealed class CurrencyRates
{
    private readonly IReadOnlyDictionary<string, decimal> _perUsd;

    public CurrencyRates()
    {
        _perUsd = RateFeed.DownloadUsdRates();
    }

    public decimal Convert(decimal amount, string from, string to)
    {
        decimal usd = amount / Rate(from);
        return Math.Round(usd * Rate(to), 2, MidpointRounding.AwayFromZero);
    }

    private decimal Rate(string currency) =>
        _perUsd.TryGetValue(currency, out decimal rate)
            ? rate
            : throw new ArgumentException($"Unknown currency '{currency}'.", nameof(currency));
}
