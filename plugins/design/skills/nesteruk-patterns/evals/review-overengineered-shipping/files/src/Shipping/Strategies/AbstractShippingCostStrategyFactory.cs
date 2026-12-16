namespace Shipping.Strategies;

public abstract class AbstractShippingCostStrategyFactory
{
    public abstract IShippingCostStrategy Create(string name);
}

public sealed class DefaultShippingCostStrategyFactory : AbstractShippingCostStrategyFactory
{
    public override IShippingCostStrategy Create(string name) => name switch
    {
        "standard" => new StandardShippingCostStrategy(),
        _ => throw new ArgumentException($"Unknown strategy '{name}'.", nameof(name)),
    };
}
