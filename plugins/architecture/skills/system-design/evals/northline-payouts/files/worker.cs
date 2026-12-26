// .NET 8 / EF Core SQL Server. EnableRetryOnFailure is enabled.
// In this incident SQL commit connection loss was classified as retryable.
// Provider timeouts surface as a custom unknown-result exception with no inner exception, outside the SQL retry policy. The broker redelivers
// when the handler throws or dies before acknowledging the delivery.
public async Task Handle(PayoutRequested message, CancellationToken ct)
{
    await using var bootstrap = await factory.CreateDbContextAsync(ct);
    await bootstrap.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var payout = await db.Payouts.SingleAsync(x => x.Id == message.Id, ct);
        if (payout.State == PayoutState.Paid) return;
        var receipt = await provider.TransferAsync(payout.Payload, payout.ProviderKey, ct);
        payout.MarkPaid(receipt.TransferId);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    });
    await broker.AckAsync(message, ct);
}

// The operator replay consumer uses the same provider client. It loads
// the saved payload and submits with the replacement key from its job.
// It can run concurrently with Handle. Neither path claims the payout
// before calling the provider. Both paths use the same egress gateway.
