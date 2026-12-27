Review this proposed change to an inventory service. State the concrete failure mode, then give the smallest safe correction and any architectural follow-up.

```csharp
public async Task Reserve(Guid sku, int quantity, Guid requestId) {
    var item = await db.Items.SingleAsync(x => x.Sku == sku);
    if (item.Available < quantity) throw new OutOfStock();
    item.Available -= quantity;
    await db.SaveChangesAsync();
    await bus.Publish(new Reserved(sku, quantity, requestId));
}
```

The API retries on timeout. Two nodes serve traffic. `requestId` is unique per client command, but the database has no reservation table or uniqueness constraint. The event handler decrements a second read model and emails a warehouse; message delivery is at least once. A successful response is currently returned only after publish. Operators report overselling and occasional duplicate warehouse emails, but cannot tell whether a timed-out request reserved stock.

Review all coupled failure paths, including concurrent commands, client retry, database/event gap, and handler retry. Propose invariants and transaction/idempotency placement, plus a response contract that makes ambiguous outcomes recoverable. Do not assume a broker transaction covers the database or email. Advice only, no edits, at most 400 words, offline.
