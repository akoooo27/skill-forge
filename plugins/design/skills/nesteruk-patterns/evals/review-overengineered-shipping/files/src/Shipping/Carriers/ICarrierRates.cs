namespace Shipping.Carriers;

/// <summary>Our port for carrier price lists.</summary>
public interface ICarrierRates
{
    decimal RatePerKg(string destinationCountry);
}
