using Microsoft.EntityFrameworkCore;

namespace DepotService;

// Proposed binary. The running binary uses DispatchCode as the CLR and SQL property.
public sealed class Depot
{
    public long DepotId { get; set; }
    public string RoutingCode { get; set; } = "";
}

public sealed class DepotDb(DbContextOptions<DepotDb> options) : DbContext(options)
{
    public DbSet<Depot> Depots => Set<Depot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Depot>().ToTable("Depot", "ops");
        modelBuilder.Entity<Depot>().Property(d => d.DepotId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Depot>().Property(d => d.RoutingCode).HasMaxLength(24).IsRequired();
    }
}

public sealed class DepotWriter(DepotDb db)
{
    public async Task<long> CreateAsync(string code, CancellationToken cancellationToken)
    {
        var depot = new Depot { RoutingCode = code };
        db.Depots.Add(depot);
        await db.SaveChangesAsync(cancellationToken);
        return depot.DepotId;
    }

    public async Task RecodeAsync(long id, string code, CancellationToken cancellationToken)
    {
        var depot = await db.Depots.SingleAsync(x => x.DepotId == id, cancellationToken);
        depot.RoutingCode = code;
        await db.SaveChangesAsync(cancellationToken);
    }
}
