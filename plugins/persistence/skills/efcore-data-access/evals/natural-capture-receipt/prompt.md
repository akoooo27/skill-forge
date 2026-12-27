We close a warehouse receipt from a handheld scanner. The scanner can resend the exact request with the same (WarehouseId, ScanId), and occasionally generates two different ScanIds for the same receipt. We must give an exact replay its original successful response even if a different response would be produced from current data. Reusing a ScanId with a different ReceiptId or DeclaredCount is a request conflict. No receipt may be closed twice, and each successful close creates one durable message for the existing outbox relay. Can you review the handler and tell me what to change? Please keep it to a read-only review.

The EF Core SQL Server handler currently runs this inside the configured retrying execution strategy:

    receipt = await db.Receipts.SingleAsync(r => r.WarehouseId == w && r.Id == receiptId);
    if (receipt.State != Open) return Conflict;
    receipt.State = Closed;
    receipt.FinalCount = declaredCount;
    await db.SaveChangesAsync();
    db.Outbox.Add(new ReceiptClosed(Guid.NewGuid(), w, receiptId, declaredCount));
    await db.SaveChangesAsync();
    return Ok(receipt.Id, receipt.FinalCount);

The receipt key is (WarehouseId, Id). It has no concurrency token. Each SaveChanges makes its own transaction today. A new ScanResults table can be deployed first, with a unique key on (WarehouseId, ScanId). Its row can store request fields and the full successful response. The outbox relay reads only committed rows and can redeliver an individual row. The message contract already carries a stable message ID for consumers. A schema change to the Receipts table is off the table this week. Conditional updates and rows affected are supported by our deployed provider.

Two traces from staging:

- A and B, different ScanIds for one receipt, both read Open. A commits its receipt update, B commits its update, then each saves a distinct outbox row.
- C commits a test transaction containing its receipt, result, and outbox changes. The database connection drops during commit acknowledgement. The strategy calls the delegate again. Its first check is the now-Closed receipt, so it returns Conflict to an exact replay. The SQL error report does not establish whether a dropped commit completed.

The team already tested turning off lazy loading and changing the outbox PK from Guid to long. A teammate suggests using early lookup of ScanResults as our only double-close guard. Describe the race and retry cases your proposal would cover, and the evidence you would use to verify it.
