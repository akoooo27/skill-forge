using Shipping;
using Shipping.Carriers;

namespace Shipping.Tests;

public class ShippingQuoteServiceTests
{
    [Fact]
    public void A_domestic_parcel_costs_rate_times_weight_plus_handling()
    {
        var sut = new ShippingQuoteService(new FixedRates(4m));

        Assert.Equal(10.50m, sut.Quote(new Parcel(2m, "US")));
    }

    [Fact]
    public void Light_parcels_are_charged_for_half_a_kilo()
    {
        var sut = new ShippingQuoteService(new FixedRates(4m));

        Assert.Equal(4.50m, sut.Quote(new Parcel(0.1m, "US")));
    }

    private sealed class FixedRates(decimal rate) : ICarrierRates
    {
        public decimal RatePerKg(string destinationCountry) => rate;
    }
}
