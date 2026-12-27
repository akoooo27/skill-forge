using Microsoft.EntityFrameworkCore;

namespace RiverOps;

public sealed class ShiftDb(DbContextOptions<ShiftDb> options) : DbContext(options)
{
    public DbSet<ReleaseAuthorization> ReleaseAuthorizations => Set<ReleaseAuthorization>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<ReleaseAuthorization>(entity =>
        {
            entity.ToTable("ReleaseAuthorizations");
            entity.HasKey(x => new { x.DistrictId, x.ShiftId, x.OperatorId });
            entity.HasIndex(x => new { x.DistrictId, x.ShiftId, x.Enabled });
        });
    }
}

public sealed class ReleaseAuthorization
{
    public int DistrictId { get; set; }
    public long ShiftId { get; set; }
    public int OperatorId { get; set; }
    public bool Enabled { get; set; }
}
