using Shipping.Carriers;
using Shipping.Strategies;

namespace Shipping;

public sealed class ShippingQuoteService
{
    private readonly ICarrierRates _rates;

    public ShippingQuoteService(ICarrierRates rates) => _rates = rates;

    public decimal Quote(Parcel parcel)
    {
        var registry = ShippingStrategyRegistry.Instance;
        IShippingCostStrategy strategy = registry.Factory.Create(registry.CurrentStrategyName);
        return strategy.Calculate(parcel, _rates.RatePerKg(parcel.DestinationCountry));
    }
}
