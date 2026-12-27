using Microsoft.EntityFrameworkCore;

namespace Fulfillment;

public sealed class Shipment
{
    public long Id { get; set; }
    public string Reference { get; set; } = "";
    public string State { get; set; } = "New";
}

public sealed class Depot
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
}

public sealed class FulfillmentDb(DbContextOptions<FulfillmentDb> options) : DbContext(options)
{
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Depot> Depots => Set<Depot>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Shipment>(e =>
        {
            e.ToTable("Shipments", "dispatch");
            e.Property(s => s.Id).ValueGeneratedOnAdd();
            e.HasIndex(s => s.Reference).IsUnique();
        });
        model.Entity<Depot>().ToTable("Depots", "dispatch");
    }
}

public sealed class RegisterShipment(FulfillmentDb db)
{
    public async Task<long> RegisterAsync(string reference, CancellationToken ct)
    {
        var entity = new Shipment { Reference = reference };
        db.Shipments.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task MarkReadyAsync(long id, CancellationToken ct)
    {
        var entity = await db.Shipments.SingleAsync(s => s.Id == id, ct);
        entity.State = "Ready";
        await db.SaveChangesAsync(ct);
    }
}
