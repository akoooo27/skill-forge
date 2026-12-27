# Case: Workflow review — event delivery

Write a code review of no more than 400 words. Find concrete correctness issues, explain realistic failure sequences, and propose a proportionate repair consistent with the local rules. Avoid assuming infrastructure guarantees that are not stated.

**Local rules**
- `Orders` owns order state; `Inventory` owns reservations.
- Order placement must not report success unless its order record and an intent to reserve inventory are durably recorded.
- Event delivery is at least once. Consumers may be restarted at any instruction boundary.
- Inventory reservation uses a stable order ID as its idempotency key. A rejected reservation must eventually be reflected in the order state.

**Proposed code**
```csharp
public async Task<IResult> Place(PlaceOrder request, CancellationToken ct)
{
    var order = Order.Create(request.CustomerId, request.Items);
    await orders.SaveChangesAsync(ct);
    await bus.Publish(new ReserveInventory(order.Id, request.Items), ct);
    return Results.Ok(order.Id);
}

public async Task Handle(ReserveInventory message, CancellationToken ct)
{
    var result = await inventory.Reserve(message.OrderId, message.Items, ct);
    if (!result.Accepted) return;
    await inventory.SaveChangesAsync(ct);
    await bus.Publish(new InventoryReserved(message.OrderId), ct);
}
```

The `orders.SaveChangesAsync` call persists tracked changes but its implementation is otherwise unspecified. Review only what the evidence supports. Recommend how to make the workflow recoverable and what failure cases to test.
