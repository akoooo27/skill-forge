using Microsoft.EntityFrameworkCore;

static class HoldHandlers {
    public static Task<int> ConfirmAsync(WarehouseDb db, long id, DateTimeOffset now) =>
        db.Holds.Where(h => h.Id == id && h.State == HoldState.Active && h.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(h => h.State, HoldState.Confirmed));

    public static Task<int> ExtendAsync(WarehouseDb db, long id, DateTimeOffset expiry) =>
        db.Holds.Where(h => h.Id == id && h.State == HoldState.Active)
            .ExecuteUpdateAsync(s => s.SetProperty(h => h.ExpiresAt, expiry));

    public static async Task SweepAsync(WarehouseDb db, DateTimeOffset cutoff) {
        var candidates = await db.Holds.AsTracking()
            .Where(h => h.State == HoldState.Active && h.ExpiresAt <= cutoff)
            .OrderBy(h => h.Id).Take(100).ToListAsync();
        await using var tx = await db.Database.BeginTransactionAsync();
        foreach (var h in candidates) {
            h.State = HoldState.Expired;
            await db.Bins.Where(b => b.Id == h.BinId)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.Reserved, b => b.Reserved - h.Quantity));
            db.Outbox.Add(new OutboxMessage { Id = $"expired:{h.Id}", Payload = $"{{\"holdId\":{h.Id}}}" });
        }
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
