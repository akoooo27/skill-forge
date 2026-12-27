public sealed class OrderService(RentalDb db, IInventory inventory) : IOrders
{
    public async Task<Guid> Place(CheckoutRequest req)
    {
        var order = new Order(Guid.NewGuid(), req.Sku, req.Quantity, "Pending");
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await inventory.Reserve(req.Sku, req.Quantity);
        order.Status = "Confirmed";
        await db.SaveChangesAsync();
        return order.Id;
    }
}
