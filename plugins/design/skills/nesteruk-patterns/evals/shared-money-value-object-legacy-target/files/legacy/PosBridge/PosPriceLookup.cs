using Pricing;

namespace PosBridge
{
    /// <summary>Entry point the POS client calls through COM interop.</summary>
    public sealed class PosPriceLookup
    {
        private readonly PriceList _prices;

        public PosPriceLookup(PriceList prices)
        {
            _prices = prices;
        }

        public string Describe(string sku)
        {
            var price = _prices.PriceOf(sku);
            return sku + ": " + price.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " " + price.Currency;
        }
    }
}
