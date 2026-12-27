using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace MeterLedger;

public sealed class LedgerDb(DbContextOptions<LedgerDb> options) : DbContext(options)
{
    public DbSet<MeterEvent> Events => Set<MeterEvent>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var entity = model.Entity<MeterEvent>();
        entity.ToTable("MeterEvents");
        entity.HasKey(e => e.EventId);
        entity.Property(e => e.OccurredAt).HasColumnType("timestamp with time zone");
        entity.HasIndex(e => new { e.NetworkId, e.OccurredAt, e.EventId });
    }
}

public sealed class MeterEvent
{
    public Guid EventId { get; set; }
    public int NetworkId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public decimal Reading { get; set; }
}

public sealed record ReportLine(Guid EventId, string Stamp, decimal Reading);

public sealed class ReportLedger(LedgerDb db)
{
    public async Task Record(int networkId, Guid signedEventId, string signedTimestamp,
        decimal reading, bool normalizeInput, CancellationToken stop)
    {
        var parsed = DateTimeOffset.ParseExact(signedTimestamp, "yyyy-MM-dd'T'HH:mm:sszzz",
            CultureInfo.InvariantCulture);
        db.Events.Add(new MeterEvent
        {
            NetworkId = networkId, EventId = signedEventId, Reading = reading,
            OccurredAt = normalizeInput ? parsed.ToUniversalTime() : parsed
        });
        await db.SaveChangesAsync(stop);
    }

    public async Task<IReadOnlyList<ReportLine>> FirstPage(int networkId, DateTimeOffset start,
        DateTimeOffset end, CancellationToken stop)
    {
        var from = start.ToUniversalTime();
        var until = end.ToUniversalTime();
        var rows = await db.Events.AsNoTracking()
            .Where(e => e.NetworkId == networkId && e.OccurredAt >= from && e.OccurredAt < until)
            .OrderBy(e => e.OccurredAt).ThenBy(e => e.EventId)
            .Take(250).ToListAsync(stop);
        return rows.Select(e => new ReportLine(e.EventId,
            e.OccurredAt.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture),
            e.Reading)).ToArray();
    }
}
