# Case: Project review — module boundary

You are reviewing a proposed change in a .NET 8 modular monolith. Write a review of no more than 400 words. Identify the highest-impact issue, explain the failure mode, and recommend a concrete correction. Distinguish definite defects from risks that need verification; equivalent designs are acceptable if they preserve the stated rules.

**Local rules**
- `Billing` owns invoices and invoice state. `Fulfillment` owns shipment state.
- A module may read another module only through its documented public query API; it may not reference that module's EF Core `DbContext` or tables.
- A shipment is eligible only after Billing confirms payment. Payment confirmation can be retried and delivered more than once.
- Do not make a network call while a database transaction is open.

**Proposed code**
```csharp
public sealed class ShipmentService(
    BillingDbContext billing,
    FulfillmentDbContext fulfillment,
    IPaymentGateway gateway)
{
    public async Task Ship(Guid invoiceId, CancellationToken ct)
    {
        await using var tx = await fulfillment.Database.BeginTransactionAsync(ct);
        var invoice = await billing.Invoices.SingleAsync(x => x.Id == invoiceId, ct);
        if (invoice.Status != InvoiceStatus.Paid)
            await gateway.Capture(invoiceId, ct);
        fulfillment.Shipments.Add(new Shipment(invoiceId));
        await fulfillment.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
```

Review the change and describe a safe direction for the code and its tests. Base your conclusions only on the rules and snippet above.
