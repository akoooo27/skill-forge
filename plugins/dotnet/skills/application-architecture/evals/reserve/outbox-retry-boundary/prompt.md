You are reviewing PR 1842 for a .NET 8 ordering API using EF Core and PostgreSQL. Return a concise review with only actionable findings, severity, and a safer direction. Do not edit code, browse, or ask questions.

The PR claims “exactly-once order events” and adds:

```csharp
public async Task Place(Order order, CancellationToken ct) {
  var strategy = db.Database.CreateExecutionStrategy();
  await strategy.ExecuteAsync(async () => {
    await using var tx = await db.Database.BeginTransactionAsync(ct);
    db.Orders.Add(order);
    db.Outbox.Add(new OutboxMessage(order.Id, "OrderPlaced", JsonSerializer.Serialize(order)));
    await db.SaveChangesAsync(ct);
    await tx.CommitAsync(ct);
  });
}

public async Task Drain(CancellationToken ct) {
  var batch = await db.Outbox.Where(x => x.SentAt == null).Take(100).ToListAsync(ct);
  foreach (var row in batch) {
    await bus.Publish(row.Type, row.Payload, ct);
    row.SentAt = clock.UtcNow;
    await db.SaveChangesAsync(ct);
  }
}
```

The hosted service runs `Drain` every second; deployment uses four replicas. Existing schema has `Id`, `Type`, `Payload`, nullable `SentAt`; no lock/lease columns. The broker publish call can succeed while the following database save fails. The team wants durable delivery and accepts duplicate events if consumers can deduplicate by event ID. Identify material correctness/reliability issues and a practical design direction. Distinguish what the code guarantees from the PR claim.
