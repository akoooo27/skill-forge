namespace Shipping.Strategies;

public sealed class StandardShippingCostStrategy : IShippingCostStrategy
{
    public string Name => "standard";

    public decimal Calculate(Parcel parcel, decimal carrierRate) =>
        Math.Round(carrierRate * Math.Max(parcel.WeightKg, 0.5m) + 2.50m, 2, MidpointRounding.AwayFromZero);
}
