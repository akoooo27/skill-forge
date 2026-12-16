namespace Shipping.Strategies;

public interface IShippingCostStrategy
{
    string Name { get; }

    decimal Calculate(Parcel parcel, decimal carrierRate);
}
