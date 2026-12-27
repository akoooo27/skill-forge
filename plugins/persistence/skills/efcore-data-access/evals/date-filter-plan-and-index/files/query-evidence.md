### C# before the change

```csharp
var utcDay = input.UtcDate.Date;
var results = await db.Invoices
    .Where(i => i.TenantId == tenantId && i.PostedUtc.Date == utcDay)
    .OrderByDescending(i => i.PostedUtc)
    .ThenByDescending(i => i.InvoiceId)
    .Take(100)
    .Select(i => new InvoiceRow(i.InvoiceId, i.PostedUtc, i.Number, i.Total))
    .ToListAsync(ct);
```

### Captured SQL excerpt

```sql
SELECT TOP(@take) InvoiceId, PostedUtc, Number, Total
FROM dbo.Invoice
WHERE TenantId = @tenantId AND CONVERT(date, PostedUtc) = @utcDay
ORDER BY PostedUtc DESC, InvoiceId DESC;
```

### Index and plan evidence

Existing nonclustered index `IX_Invoice_Tenant_Posted_Id` is on `(TenantId ASC, PostedUtc DESC, InvoiceId DESC)` and includes `(Number, Total)`. The table is clustered by InvoiceId. The actual plan reports `Index Seek` on `IX_Invoice_Tenant_Posted_Id`; seek predicate is `TenantId = @tenantId`; residual is `CONVERT(date, PostedUtc) = @utcDay`. No explicit sort or lookup appears in this single observed plan. For one older day on the large tenant, actual rows read are 630,400 and actual rows output are 100; logical reads 4,086. For one small-tenant request, actual rows read are 87 and output 12; logical reads 6. No after-change run, write benchmark, or plans for other parameter values are supplied.
