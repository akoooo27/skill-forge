namespace Stock;

public sealed class StockService
{
    public StockService(IStockLedger ledger) => throw new NotImplementedException();

    public StockLevel Receive(string sku, int quantity) => throw new NotImplementedException();

    public StockLevel Reserve(string sku, int quantity) => throw new NotImplementedException();
}
