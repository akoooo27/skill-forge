public async Task SubmitAsync(RefundRow row, CancellationToken ct)
{
    if (row.ProviderReceipt is not null)
        return;

    if (row.AttemptId is null)
    {
        row.AttemptId = Guid.NewGuid();
        await db.SaveChangesAsync(ct);
    }

    var receipt = await gateway.RefundAsync(
        options.MerchantAccount, row.PaymentRef, row.AmountMinor,
        idempotencyKey: row.AttemptId.Value.ToString("N"),
        reference: row.RefundId.ToString("N"), cancellationToken: ct);

    row.ProviderReceipt = receipt.Id;
    await db.SaveChangesAsync(ct);
}

// Production run notes
// RefundId is the local SQL primary key. Ingest inserts on first sight.
// A repeated RefundId returns 202 without resetting an existing row.
// Queue delivery is at least once. Scans can enqueue rows with no receipt.
// A timeout leaves the row eligible for another attempt.
// West uses an asynchronous SQL replica. Promotion may lose up to 60 seconds of committed writes.
// The current merchant account credential can be provisioned in either region.
// The worker times out its HTTP request after 10 seconds. The provider can continue processing it.
