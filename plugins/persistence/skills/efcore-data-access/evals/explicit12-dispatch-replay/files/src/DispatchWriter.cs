using Microsoft.EntityFrameworkCore;

namespace Shipping;

public sealed class Dispatch
{
    public long Id { get; set; }
    public int TenantId { get; set; }
    public string Parcel { get; set; } = "";
}

public sealed class Outbox
{
    public long Id { get; set; }
    public long DispatchId { get; set; }
    public string EventType { get; set; } = "";
}

public sealed record CreateDispatch(int TenantId, Guid OperationId, string Parcel);

public sealed class ShippingDb(DbContextOptions<ShippingDb> options) : DbContext(options)
{
    public DbSet<Dispatch> Dispatches => Set<Dispatch>();
    public DbSet<Outbox> Outbox => Set<Outbox>();

    public static DbContextOptions<ShippingDb> BuildOptions(string connectionString) =>
        new DbContextOptionsBuilder<ShippingDb>()
            .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure())
            .Options;

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Dispatch>().ToTable("Dispatch");
        model.Entity<Dispatch>().Property(d => d.Parcel).HasMaxLength(64);
        model.Entity<Outbox>().ToTable("Outbox");
        model.Entity<Outbox>().Property(o => o.EventType).HasMaxLength(40);
        model.Entity<Outbox>().HasOne<Dispatch>().WithMany().HasForeignKey(o => o.DispatchId);
    }
}

public sealed class DispatchWriter(ShippingDb db)
{
    public Task<long> Create(CreateDispatch request, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            var dispatch = new Dispatch { TenantId = request.TenantId, Parcel = request.Parcel };
            db.Dispatches.Add(dispatch);
            await db.SaveChangesAsync(ct);

            db.Outbox.Add(new Outbox { DispatchId = dispatch.Id, EventType = "DispatchCreated" });
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return dispatch.Id;
        });
    }
}
