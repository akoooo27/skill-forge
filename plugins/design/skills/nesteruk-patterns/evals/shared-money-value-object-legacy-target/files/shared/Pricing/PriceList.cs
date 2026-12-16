using System;
using System.Collections.Generic;

namespace Pricing
{
    public sealed class PriceList
    {
        private readonly Dictionary<string, (decimal Amount, string Currency)> _prices =
            new Dictionary<string, (decimal Amount, string Currency)>(StringComparer.OrdinalIgnoreCase);

        public void Set(string sku, decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU is required.", nameof(sku));
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3) throw new ArgumentException("Use a 3-letter ISO currency code.", nameof(currency));
            _prices[sku] = (amount, currency.ToUpperInvariant());
        }

        public (decimal Amount, string Currency) PriceOf(string sku)
        {
            if (!_prices.TryGetValue(sku, out var price)) throw new KeyNotFoundException("No price for " + sku + ".");
            return price;
        }
    }
}
