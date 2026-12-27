using Microsoft.EntityFrameworkCore;

public sealed class DispatchDb(DbContextOptions<DispatchDb> options) : DbContext(options)
{
    public DbSet<Parcel> Parcels => Set<Parcel>();
    public DbSet<Scan> Scans => Set<Scan>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Parcel>().HasKey(x => new { x.TenantId, x.ParcelNo });
        model.Entity<Scan>().HasKey(x => x.ScanId);
        model.Entity<Scan>().HasOne<Parcel>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.ParcelNo });
    }
}

public sealed record Parcel(Guid TenantId, long ParcelNo, string Label, bool Closed);
public sealed record Scan(long ScanId, Guid TenantId, long ParcelNo,
    DateTimeOffset OccurredAt, bool BoardVisible, string Facility);
public sealed record BoardRow(long ParcelNo, string Label, DateTimeOffset? ScanTime, string? Facility);

public sealed class Board(DispatchDb db)
{
    public async Task<IReadOnlyList<BoardRow>> Read(Guid tenant, long after, CancellationToken ct)
    {
        var parcels = await db.Parcels.AsNoTracking()
            .Where(x => x.TenantId == tenant && !x.Closed && x.ParcelNo > after)
            .OrderBy(x => x.ParcelNo).Take(120).ToListAsync(ct);
        var rows = new List<BoardRow>(parcels.Count);
        foreach (var parcel in parcels)
        {
            var scan = await db.Scans.AsNoTracking()
                .Where(x => x.TenantId == tenant && x.ParcelNo == parcel.ParcelNo && x.BoardVisible)
                .OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.ScanId)
                .FirstOrDefaultAsync(ct);
            rows.Add(new(parcel.ParcelNo, parcel.Label, scan?.OccurredAt, scan?.Facility));
        }
        return rows;
    }
}
