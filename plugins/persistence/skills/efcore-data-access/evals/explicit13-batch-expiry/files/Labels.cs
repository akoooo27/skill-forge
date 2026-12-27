using Microsoft.EntityFrameworkCore;

namespace Shipping.Labels;

public enum LabelState { Pending, Paid, Expired }

public sealed class Label
{
    public long Id { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public LabelState State { get; set; }
    public byte[] Version { get; set; } = [];
}

public sealed class LabelEvent
{
    public long Id { get; set; }
    public long LabelId { get; set; }
    public string EventType { get; set; } = "";
}

public sealed class LabelsDb(DbContextOptions<LabelsDb> options) : DbContext(options)
{
    public DbSet<Label> Labels => Set<Label>();
    public DbSet<LabelEvent> LabelEvents => Set<LabelEvent>();

    protected override void OnModelCreating(ModelBuilder model) =>
        model.Entity<Label>().Property(l => l.Version).IsRowVersion();
}

public sealed class ExpiryJob(LabelsDb db)
{
    public async Task<int> Expire(DateTime cutoffUtc, CancellationToken cancellationToken)
    {
        var candidateIds = await db.Labels.Where(l => l.State == LabelState.Pending
                && l.ExpiresAtUtc <= cutoffUtc)
            .OrderBy(l => l.Id).Select(l => l.Id)
            .Take(200).ToListAsync(cancellationToken);

        var count = await db.Labels.Where(l => candidateIds.Contains(l.Id))
            .ExecuteUpdateAsync(update => update.SetProperty(l => l.State, LabelState.Expired),
                cancellationToken);

        foreach (var id in candidateIds)
            db.LabelEvents.Add(new LabelEvent { LabelId = id, EventType = "Expired" });

        await db.SaveChangesAsync(cancellationToken);
        return count;
    }
}

public sealed class PaymentService(LabelsDb db)
{
    public async Task<bool> TryConfirm(long labelId, CancellationToken cancellationToken)
    {
        var label = await db.Labels.SingleAsync(l => l.Id == labelId, cancellationToken);
        if (label.State != LabelState.Pending)
            return false;

        label.State = LabelState.Paid;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
}
