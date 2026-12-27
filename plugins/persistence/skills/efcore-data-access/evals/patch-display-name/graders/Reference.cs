using Microsoft.EntityFrameworkCore;

public static class Patch
{
    public static async Task<PatchOutcome> ApplyAsync(
        BoardDb db, string tenant, int cardId, RenameCard change,
        CancellationToken cancellationToken = default)
    {
        var name = change.DisplayName?.Trim();
        if (change.ExpectedVersion <= 0 || string.IsNullOrWhiteSpace(name) || name.Length > 60)
            return PatchOutcome.Invalid;

        var card = await db.Cards.SingleOrDefaultAsync(
            card => card.Tenant == tenant && card.Id == cardId, cancellationToken);
        if (card is null)
            return PatchOutcome.NotFound;

        db.Entry(card).Property(card => card.Version).OriginalValue = change.ExpectedVersion;
        card.DisplayName = name;
        card.Version++;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return PatchOutcome.Applied;
        }
        catch (DbUpdateConcurrencyException)
        {
            return PatchOutcome.Conflict;
        }
    }
}
