using Microsoft.EntityFrameworkCore;

public static class Transfer
{
    public static async Task<TransferOutcome> MoveAsync(
        WalletDb db, int fromId, int toId, int amountCents,
        CancellationToken cancellationToken = default)
    {
        if (fromId == toId || amountCents <= 0)
            return TransferOutcome.Rejected;

        var from = await db.Accounts.SingleOrDefaultAsync(account => account.Id == fromId, cancellationToken);
        var to = await db.Accounts.SingleOrDefaultAsync(account => account.Id == toId, cancellationToken);
        if (from is null || to is null || from.BalanceCents < amountCents
            || to.BalanceCents > int.MaxValue - amountCents)
            return TransferOutcome.Rejected;

        from.BalanceCents -= amountCents;
        await db.SaveChangesAsync(cancellationToken);

        to.BalanceCents += amountCents;
        db.TransferEntries.Add(new TransferEntry
        {
            FromAccountId = fromId,
            ToAccountId = toId,
            AmountCents = amountCents
        });
        await db.SaveChangesAsync(cancellationToken);
        return TransferOutcome.Completed;
    }
}
