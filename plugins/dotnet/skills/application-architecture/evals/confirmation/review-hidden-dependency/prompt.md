# Review a proposed change

You own the architecture review for Harbor, a .NET 11 service that bills marina customers. Review the proposed change below as a pull request. Give a disposition, identify concrete defects and non-defects, and state the smallest safe revision before merge. Ground claims in the diff and repository facts. Do not invent files, runtime behavior, or requirements.

## Repository facts

`BillingService` is scoped. `IBillingStore` is implemented by `SqlBillingStore`; `GetOpenInvoiceAsync` and `MarkPaidAsync` use the same scoped `HarborDbContext`. `BillingWorker` is a hosted singleton and currently creates an async scope per invoice before resolving `BillingService`. `BillingService` is also called from an HTTP endpoint. The store's `MarkPaidAsync` currently saves immediately. The worker retries failed invoices on the next poll. The unique index `(InvoiceId, PaymentAttempt)` exists in the database, but no caller currently supplies a stable attempt number.

## Proposed diff

```diff
diff --git a/Harbor/BillingService.cs b/Harbor/BillingService.cs
index 3b1..9aa 100644
--- a/Harbor/BillingService.cs
+++ b/Harbor/BillingService.cs
@@ -1,11 +1,9 @@
 public sealed class BillingService(IBillingStore store, IPaymentGateway gateway)
 {
     public async Task ChargeAsync(Guid invoiceId, CancellationToken ct)
     {
         var invoice = await store.GetOpenInvoiceAsync(invoiceId, ct);
         var receipt = await gateway.ChargeAsync(invoice.CustomerId, invoice.Amount, ct);
-        invoice.PaidAt = DateTimeOffset.UtcNow;
-        invoice.ReceiptId = receipt.Id;
-        await store.MarkPaidAsync(invoice, ct);
+        await store.MarkPaidAsync(invoice with { ReceiptId = receipt.Id }, ct);
     }
 }
diff --git a/Harbor/SqlBillingStore.cs b/Harbor/SqlBillingStore.cs
index 91c..7e0 100644
--- a/Harbor/SqlBillingStore.cs
+++ b/Harbor/SqlBillingStore.cs
@@ -1,11 +1,18 @@
 public sealed class SqlBillingStore(HarborDbContext db) : IBillingStore
 {
+    private static readonly SemaphoreSlim Gate = new(1, 1);
     public Task<Invoice> GetOpenInvoiceAsync(Guid id, CancellationToken ct) =>
         db.Invoices.SingleAsync(x => x.Id == id && x.PaidAt == null, ct);

     public async Task MarkPaidAsync(Invoice invoice, CancellationToken ct)
     {
-        invoice.PaidAt = DateTimeOffset.UtcNow;
-        await db.SaveChangesAsync(ct);
+        await Gate.WaitAsync(ct);
+        try
+        {
+            db.Update(invoice);
+            invoice.PaidAt = DateTimeOffset.UtcNow;
+            await db.SaveChangesAsync(ct);
+        }
+        finally { Gate.Release(); }
     }
 }
```

The entity declaration is `public sealed class Invoice { public Guid Id { get; set; } public Guid CustomerId { get; set; } public decimal Amount { get; set; } public DateTimeOffset? PaidAt { get; set; } public string? ReceiptId { get; set; } }`. Existing database schema and deployments cannot be changed in this PR. Review correctness under simultaneous HTTP and worker calls, and distinguish issues the diff actually causes from concerns already present or unsupported by the facts. No code edits are requested.
