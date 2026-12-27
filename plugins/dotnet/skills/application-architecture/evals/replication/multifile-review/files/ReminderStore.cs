public sealed class ReminderStore(AppDb db) : IReminderStore
{
    public Task<Reminder?> Get(Guid id, CancellationToken ct) =>
        db.Reminders.SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task MarkSent(Guid id, DateTime timestamp, CancellationToken ct)
    {
        var row = await db.Reminders.SingleAsync(x => x.Id == id, ct);
        row.SentAtUtc = timestamp;
        await db.SaveChangesAsync(ct);
    }
}
