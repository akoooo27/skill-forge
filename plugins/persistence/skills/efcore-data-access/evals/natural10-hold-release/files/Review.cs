using Microsoft.EntityFrameworkCore;

public sealed class InventoryDb(DbContextOptions<InventoryDb> options) : DbContext(options)
{
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<HoldRelease> Releases => Set<HoldRelease>();
    protected override void OnModelCreating(ModelBuilder model)
        => model.Entity<HoldRelease>().HasKey(x => x.HoldId);
}

public sealed class Unit
{
    public long Id { get; set; }
    public Guid? HoldId { get; set; }
}
public sealed class HoldRelease
{
    public Guid HoldId { get; set; }
    public long UnitId { get; set; }
}

public sealed class Checkout(InventoryDb db)
{
    public async Task Cancel(long unitId, Guid holdId, CancellationToken ct)
    {
        var unit = await db.Units.AsNoTracking().SingleAsync(u => u.Id == unitId, ct);
        if (unit.HoldId != holdId)
            return;

        await db.Units.Where(u => u.Id == unitId)
            .ExecuteUpdateAsync(set => set.SetProperty(u => u.HoldId, (Guid?)null), ct);
        db.Releases.Add(new HoldRelease { UnitId = unitId, HoldId = holdId });
        await db.SaveChangesAsync(ct);
    }
}
