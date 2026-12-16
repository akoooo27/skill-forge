namespace Shipping.Strategies;

/// <summary>Global access point so any class can get the configured factory.</summary>
public sealed class ShippingStrategyRegistry
{
    private static readonly Lazy<ShippingStrategyRegistry> LazyInstance = new(() => new ShippingStrategyRegistry());

    private ShippingStrategyRegistry()
    {
    }

    public static ShippingStrategyRegistry Instance => LazyInstance.Value;

    public AbstractShippingCostStrategyFactory Factory { get; set; } = new DefaultShippingCostStrategyFactory();

    public string CurrentStrategyName { get; set; } = "standard";
}
