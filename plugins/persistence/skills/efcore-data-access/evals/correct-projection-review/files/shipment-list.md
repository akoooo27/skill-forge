```csharp
public async Task<List<ShipmentRow>> GetShipments(
    int tenantId, int page, int size, CancellationToken ct) =>
    await db.Shipments
        .Where(s => s.TenantId == tenantId && !s.IsCanceled)
        .OrderByDescending(s => s.CreatedUtc)
        .ThenByDescending(s => s.Id)
        .Skip(page * size)
        .Take(size)
        .Select(s => new ShipmentRow(s.Id, s.CreatedUtc, s.Customer.DisplayName))
        .ToListAsync(ct);
```

`ShipmentRow` is a record containing only `int`, `DateTime` and `string`. The test captured one SQL command with a join, tenant and cancellation predicates, and server-side paging. `ChangeTracker.Entries()` was empty in the fresh query context afterwards.
