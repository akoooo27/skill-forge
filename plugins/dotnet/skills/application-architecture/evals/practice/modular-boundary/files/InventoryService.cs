public sealed class InventoryService(RentalDb db) : IInventory
{
    public async Task Reserve(string sku, int quantity)
    {
        var stock = await db.Stock.SingleAsync(x => x.Sku == sku);
        if (stock.Available < quantity) throw new InvalidOperationException("Out of stock");
        stock.Available -= quantity;
        await db.SaveChangesAsync();
    }
}
