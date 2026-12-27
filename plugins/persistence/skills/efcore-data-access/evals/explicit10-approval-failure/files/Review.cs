using Microsoft.EntityFrameworkCore;

public sealed class WorkflowDb(DbContextOptions<WorkflowDb> options) : DbContext(options)
{
    public DbSet<Approval> Approvals => Set<Approval>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    protected override void OnModelCreating(ModelBuilder model)
        => model.Entity<Approval>().Property(x => x.Version).IsRowVersion();
}

public sealed class Approval
{
    public int Id { get; set; }
    public bool Approved { get; set; }
    public byte[] Version { get; set; } = [];
}

public sealed class AuditEntry
{
    public int Id { get; set; }
    public int ApprovalId { get; set; }
}

public sealed class Approver(WorkflowDb db)
{
    public async Task<int> Approve(Approval submitted, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        db.AuditEntries.Add(new AuditEntry { ApprovalId = submitted.Id });
        await db.SaveChangesAsync(ct);

        var entry = db.Attach(submitted);
        entry.Property(a => a.Approved).CurrentValue = true;
        entry.Property(a => a.Approved).IsModified = true;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.CommitAsync(ct);
            return 409;
        }

        await tx.CommitAsync(ct);
        return 204;
    }
}
