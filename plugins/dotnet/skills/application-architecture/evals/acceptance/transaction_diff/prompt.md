# Diff review: transaction boundary

Review the transaction boundary in this diff. `OrdersDbContext` is scoped per request; `BillingClient` calls a remote service; order records are stored in SQL. The business flow is to reserve funds, then record the order. Explain the failure window and propose a practical correction with explicit limits. Keep under 400 words. Do not edit files or browse.

```diff
 public async Task Place(OrderDraft draft, CancellationToken ct)
 {
+    await _db.Database.BeginTransactionAsync(ct);
+    await _billing.ReserveAsync(draft.CustomerId, draft.Total, ct);
+    _db.Orders.Add(new Order(draft));
+    await _db.SaveChangesAsync(ct);
+    await _db.Database.CommitTransactionAsync(ct);
 }
```

The team argues that wrapping the method in a SQL transaction makes the whole operation atomic. Evaluate that claim. Include what should happen if the SQL write fails after the remote reservation, and mention delivery retries or duplicate requests where relevant.
