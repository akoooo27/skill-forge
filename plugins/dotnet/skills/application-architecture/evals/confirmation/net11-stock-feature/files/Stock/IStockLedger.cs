namespace Stock;

public interface IStockLedger
{
    StockLevel? Find(string sku);
    void Save(StockLevel level);
}
