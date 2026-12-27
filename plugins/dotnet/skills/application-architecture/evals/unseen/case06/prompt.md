Review the following three-file patch for a .NET 8 service that publishes invoice events. The database transaction inserts the invoice and outbox record. A worker publishes outbox rows and marks them sent. The broker provides at-least-once delivery. Each of two API replicas runs the worker. The payload factory serializes the shown InvoiceCreated contract. A general analytics consumer subscribes and needs only the invoice ID.

```diff
--- a/Infrastructure/InvoiceWriter.cs
+++ b/Infrastructure/InvoiceWriter.cs
@@
- await db.SaveChangesAsync(ct);
+ await using var tx = await db.Database.BeginTransactionAsync(ct);
+ db.Invoices.Add(invoice);
+ db.Outbox.Add(new OutboxRow(invoice.Id, "InvoiceCreated"));
+ await db.SaveChangesAsync(ct);
+ await tx.CommitAsync(ct);
```
```diff
--- a/Workers/OutboxWorker.cs
+++ b/Workers/OutboxWorker.cs
@@
- var rows = await db.Outbox.Where(x => !x.Sent).ToListAsync(ct);
+ var rows = await db.Outbox.Where(x => !x.Sent).ToListAsync(ct);
+ foreach (var row in rows) {
+   await broker.PublishAsync(row.Payload, ct);
+   row.Sent = true;
+ }
+ await db.SaveChangesAsync(ct);
```
```diff
--- a/Contracts/InvoiceCreated.cs
+++ b/Contracts/InvoiceCreated.cs
@@
+public sealed record InvoiceCreated(Guid InvoiceId, string CustomerEmail);
```

In at most 400 words, identify the highest-risk correctness issue, propose the smallest viable patch direction, and name concrete tests for duplicate delivery and privacy/contract behavior. Include one deployment or lifecycle tradeoff. Avoid broad rewrites.

Work offline. Give design or review advice only and leave files unchanged.
