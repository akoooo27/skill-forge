using Microsoft.EntityFrameworkCore;

public sealed class StockDb(DbContextOptions<StockDb> options) : DbContext(options)
{
    public DbSet<ComponentBin> ComponentBins => Set<ComponentBin>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<ComponentBin>().HasKey(b => new { b.PlantId, b.ComponentId });
        model.Entity<ComponentBin>().ToTable("ComponentBins", table =>
            table.HasCheckConstraint("CK_ComponentBins_Available", "[Available] >= 0"));
    }
}

public sealed class ComponentBin
{
    public Guid PlantId { get; set; }
    public int ComponentId { get; set; }
    public int Available { get; set; }
}
