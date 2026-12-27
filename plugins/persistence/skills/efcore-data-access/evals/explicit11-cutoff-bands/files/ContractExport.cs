using Microsoft.EntityFrameworkCore;

namespace Exports;

public sealed class ContractEvent
{
    public long Id { get; set; }
    public int OfficeId { get; set; }
    public DateTime OccurredUtc { get; set; }
    public string Summary { get; set; } = "";
}

public sealed class Office
{
    public int Id { get; set; }
    public string ZoneId { get; set; } = "";
}

public sealed class ExportDb(DbContextOptions<ExportDb> options) : DbContext(options)
{
    public DbSet<ContractEvent> Events => Set<ContractEvent>();
    public DbSet<Office> Offices => Set<Office>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<ContractEvent>().Property(x => x.OccurredUtc)
            .HasColumnType("timestamp with time zone").HasColumnName("occurred_at");
    }
}

public sealed record ExportRow(long Id, DateTime CompletedAt, string Summary);

public sealed class ContractExport(ExportDb db)
{
    public async Task<List<ExportRow>> ExportAsync(
        int officeId, DateOnly inclusiveLocalDate, CancellationToken ct)
    {
        var zoneId = await db.Offices.Where(x => x.Id == officeId)
            .Select(x => x.ZoneId).SingleAsync(ct);
        return await db.Events.AsNoTracking()
            .Where(x => x.OfficeId == officeId &&
                BusinessDate(x.OccurredUtc, zoneId) == inclusiveLocalDate)
            .OrderBy(x => x.OccurredUtc).ThenBy(x => x.Id)
            .Select(x => new ExportRow(x.Id, x.OccurredUtc, x.Summary))
            .ToListAsync(ct);
    }

    private static DateOnly BusinessDate(DateTime utc, string zoneId) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(utc, zoneId));
}
