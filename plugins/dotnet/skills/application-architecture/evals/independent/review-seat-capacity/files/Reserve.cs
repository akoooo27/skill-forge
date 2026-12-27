public sealed class ReservationService(AppDb db)
{
    public async Task<bool> Reserve(Guid eventId, Guid customerId, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var count = await db.Reservations.CountAsync(x => x.EventId == eventId, ct);
        if (count >= 100) return false;
        db.Reservations.Add(new Reservation(eventId, customerId));
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }
}
