using Microsoft.EntityFrameworkCore;

namespace SupportDesk;

public sealed class InboxQuery(SupportDb db)
{
    public async Task<IReadOnlyList<Card>> ReadAsync(
        long tenantId, long queueId, DateTime cutoffUtc, Cursor? after, CancellationToken ct)
    {
        var items = await db.Cases.AsNoTracking()
            .Where(c => c.TenantId == tenantId && c.IsOpen && c.OpenedUtc >= cutoffUtc)
            .Include(c => c.Events)
            .ToListAsync(ct);

        return items
            .Where(c => c.QueueId == queueId)
            .Where(c => after is null || c.Priority < after.Priority ||
                (c.Priority == after.Priority && c.OpenedUtc < after.OpenedUtc) ||
                (c.Priority == after.Priority && c.OpenedUtc == after.OpenedUtc && c.Id < after.Id))
            .OrderByDescending(c => c.Priority)
            .ThenByDescending(c => c.OpenedUtc)
            .ThenByDescending(c => c.Id)
            .Take(50)
            .Select(c => new Card(c.Id, c.Priority, c.OpenedUtc, c.Subject,
                c.Events.Where(e => e.VisibleToOperators)
                    .OrderByDescending(e => e.RecordedUtc)
                    .ThenByDescending(e => e.Id)
                    .Select(e => (long?)e.Id)
                    .FirstOrDefault()))
            .ToArray();
    }
}

public sealed record Cursor(int Priority, DateTime OpenedUtc, long Id);
public sealed record Card(long Id, int Priority, DateTime OpenedUtc, string Subject, long? LatestVisibleEventId);

public sealed class SupportDb(DbContextOptions<SupportDb> options) : DbContext(options)
{
    public DbSet<SupportCase> Cases => Set<SupportCase>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<SupportCase>().ToTable("support_cases");
        model.Entity<CaseEvent>().ToTable("case_events");
        model.Entity<SupportCase>().HasMany(c => c.Events).WithOne().HasForeignKey(e => e.CaseId);
    }
}

public sealed class SupportCase
{
    public long Id { get; set; }
    public long TenantId { get; set; }
    public long QueueId { get; set; }
    public bool IsOpen { get; set; }
    public int Priority { get; set; }
    public DateTime OpenedUtc { get; set; }
    public string Subject { get; set; } = "";
    public List<CaseEvent> Events { get; } = [];
}

public sealed class CaseEvent
{
    public long Id { get; set; }
    public long CaseId { get; set; }
    public bool VisibleToOperators { get; set; }
    public DateTime RecordedUtc { get; set; }
}
