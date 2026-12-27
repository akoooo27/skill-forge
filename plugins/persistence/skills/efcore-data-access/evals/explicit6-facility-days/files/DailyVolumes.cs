using Microsoft.EntityFrameworkCore;

namespace DepotReporting;

public sealed class DailyVolumes(ReportingDb db)
{
    public async Task<DayVolume[]> ReadAsync(
        long facilityId, DateOnly first, DateOnly endExclusive, CancellationToken ct)
    {
        var facility = await db.Facilities.AsNoTracking()
            .SingleAsync(f => f.Id == facilityId, ct);
        var lower = DateTime.SpecifyKind(first.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
        var upper = DateTime.SpecifyKind(endExclusive.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

        var rows = await db.Receipts
            .Where(r => r.FacilityId == facility.Id &&
                r.ArrivedUtc >= lower && r.ArrivedUtc < upper)
            .GroupBy(r => r.ArrivedUtc.Date)
            .Select(g => new { Day = g.Key, Count = g.LongCount() })
            .ToListAsync(ct);

        var counts = rows.ToDictionary(row => DateOnly.FromDateTime(row.Day), row => row.Count);
        var days = Enumerable.Range(first.DayNumber, endExclusive.DayNumber - first.DayNumber);
        return days.Select(n => DateOnly.FromDayNumber(n))
            .Select(day => new DayVolume(day, counts.GetValueOrDefault(day)))
            .ToArray();
    }
}

public sealed record DayVolume(DateOnly FacilityDate, long Receipts);

public sealed class ReportingDb(DbContextOptions<ReportingDb> options) : DbContext(options)
{
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<Receipt> Receipts => Set<Receipt>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Facility>().ToTable("facilities");
        model.Entity<Receipt>().ToTable("receipts").Property(r => r.ArrivedUtc)
            .HasColumnType("timestamp with time zone");
        model.Entity<Receipt>().HasIndex(r => new { r.FacilityId, r.ArrivedUtc });
    }
}

public sealed class Receipt
{
    public long Id { get; set; }
    public long FacilityId { get; set; }
    public DateTime ArrivedUtc { get; set; }
}

public sealed class Facility
{
    public long Id { get; set; }
    public string ZoneId { get; set; } = "";
}
