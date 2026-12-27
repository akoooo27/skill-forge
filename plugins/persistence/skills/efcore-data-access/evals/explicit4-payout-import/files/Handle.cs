public async Task Handle(PayoutMessage msg, PayoutDb db, IQueue queue, CancellationToken ct) {
    var prior = await db.BatchReceipts.AsNoTracking().SingleOrDefaultAsync(
        r => r.TenantId == msg.TenantId && r.ExternalBatchId == msg.ExternalBatchId, ct);
    if (prior is not null) { await queue.Ack(msg.DeliveryTag, ct); return; }

    await using var tx = await db.Database.BeginTransactionAsync(ct);
    int inserted = 0;
    foreach (var line in msg.Lines) {
        db.PayoutLines.Add(new PayoutLine { TenantId = msg.TenantId,
            ExternalLineId = line.ExternalLineId, ExternalBatchId = msg.ExternalBatchId,
            PayeeId = line.PayeeId, Currency = line.Currency, Amount = line.Amount });
        try { await db.SaveChangesAsync(ct); inserted++; }
        catch (DbUpdateException ex) when (IsSqlUniqueViolation(ex)) {
            logger.LogWarning("Already imported line {Line}", line.ExternalLineId);
            db.ChangeTracker.Clear();
        }
    }
    db.BatchReceipts.Add(new BatchReceipt { Id = Guid.NewGuid(), TenantId = msg.TenantId,
        ExternalBatchId = msg.ExternalBatchId, CanonicalPayloadHash = msg.CanonicalPayloadHash,
        LineCount = inserted, Total = msg.Lines.Sum(x => x.Amount), Status = "Completed" });
    await db.SaveChangesAsync(ct);
    await queue.Ack(msg.DeliveryTag, ct);
    await tx.CommitAsync(ct);
}
// IsSqlUniqueViolation checks SQL Server numbers 2601 and 2627, irrespective of index name.
