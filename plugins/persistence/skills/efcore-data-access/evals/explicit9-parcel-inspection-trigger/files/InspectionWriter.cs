using Microsoft.EntityFrameworkCore;

namespace Inspections;

public sealed class InspectionDb(DbContextOptions<InspectionDb> options) : DbContext(options)
{
    public DbSet<ParcelInspection> Inspections => Set<ParcelInspection>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var entity = model.Entity<ParcelInspection>();
        entity.ToTable("ParcelInspections");
        entity.HasKey(p => new { p.SiteId, p.ParcelId });
        entity.Property(p => p.RowVersion).IsRowVersion();
        entity.Property(p => p.CheckedUtc).ValueGeneratedOnAddOrUpdate();
    }
}

public sealed class ParcelInspection
{
    public short SiteId { get; set; }
    public long ParcelId { get; set; }
    public string Decision { get; set; } = "";
    public DateTime CheckedUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

public sealed record SavedInspection(DateTime CheckedUtc, string Version);

public sealed class InspectionWriter(InspectionDb db)
{
    public async Task<SavedInspection?> Update(short authorizedSiteId, long parcelId,
        string decision, byte[] submittedVersion, CancellationToken stop)
    {
        var parcel = await db.Inspections.SingleOrDefaultAsync(p =>
            p.SiteId == authorizedSiteId && p.ParcelId == parcelId, stop);
        if (parcel is null)
            return null;

        var tracked = db.Entry(parcel);
        tracked.Property(p => p.RowVersion).OriginalValue = submittedVersion;
        tracked.Property(p => p.Decision).CurrentValue = decision;
        tracked.Property(p => p.Decision).IsModified = true;
        await db.SaveChangesAsync(stop);
        return new SavedInspection(parcel.CheckedUtc, Convert.ToBase64String(parcel.RowVersion));
    }
}
