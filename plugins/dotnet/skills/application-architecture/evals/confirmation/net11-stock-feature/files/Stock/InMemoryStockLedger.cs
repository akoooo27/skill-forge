namespace Stock;

public sealed class InMemoryStockLedger : IStockLedger
{
    private readonly Dictionary<string, StockLevel> _levels = new(StringComparer.Ordinal);

    public StockLevel? Find(string sku) => _levels.GetValueOrDefault(sku);

    public void Save(StockLevel level) => _levels[level.Sku] = level;
}
