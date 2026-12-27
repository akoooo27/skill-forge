We run a .NET 8 order API. `CreateOrder` writes an order row and then calls a third-party inventory hold endpoint. Current code is below; advise the team on the smallest safe change and the failure behavior to test. Keep your answer under 400 words.

```csharp
public async Task<Guid> CreateOrder(OrderRequest request, CancellationToken ct)
{
    var order = new Order(request.CustomerId, request.Items);
    await db.Orders.AddAsync(order, ct);
    await db.SaveChangesAsync(ct);

    await inventory.HoldAsync(order.Id, request.Items, ct);
    return order.Id;
}
```

`HoldAsync` has a 4-second client timeout and retries twice on timeout/502. The inventory vendor may accept a hold and then lose its response. Its API supports a caller-provided idempotency key, retained for 24 hours. The database and vendor do not share a transaction. Today a failed call returns 500, but the order remains persisted; clients commonly retry the same POST with a new request ID. Support requires that a confirmed order never silently lack a hold. Product permits an order to remain pending for at most 10 minutes, after which it must be canceled or surfaced for staff action. No queue or outbox exists yet.

Recommend a concrete approach, explain the ambiguous timeout and retry path, and state what should happen to the customer-visible order state. Include one failure-path check that would distinguish your approach from the current behavior.
