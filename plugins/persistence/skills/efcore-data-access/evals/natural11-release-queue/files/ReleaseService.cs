using Microsoft.EntityFrameworkCore;

namespace Transfers;

public sealed class Transfer
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public string Status { get; set; } = "Held";
    public string? ReleasedBy { get; set; }
    public DateTimeOffset? ReleasedAt { get; set; }
}

public sealed class ReleaseNotice
{
    public long Id { get; set; }
    public long TransferId { get; set; }
    public Guid CommandId { get; set; }
    public string Operator { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class DispatchDb(DbContextOptions<DispatchDb> options) : DbContext(options)
{
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<ReleaseNotice> ReleaseNotices => Set<ReleaseNotice>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ReleaseNotice>().HasIndex(x => x.CommandId).IsUnique();
    }
}

public sealed class ReleaseService(DispatchDb db, TimeProvider time)
{
    public async Task<string> ReleaseAsync(
        long transferId, long accountId, Guid commandId, string principal, CancellationToken ct)
    {
        if (await db.ReleaseNotices.AnyAsync(n => n.CommandId == commandId, ct))
            return "released";

        var transfer = await db.Transfers.SingleAsync(
            t => t.Id == transferId && t.AccountId == accountId, ct);
        if (transfer.Status != "Held")
            return "already processed";

        var now = time.GetUtcNow();
        transfer.Status = "Released";
        transfer.ReleasedAt = now;
        transfer.ReleasedBy = principal;
        db.ReleaseNotices.Add(new ReleaseNotice
        {
            TransferId = transfer.Id, CommandId = commandId,
            Operator = principal, CreatedAt = now
        });

        await db.SaveChangesAsync(ct);
        return "released";
    }
}
