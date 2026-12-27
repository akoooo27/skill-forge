using Microsoft.EntityFrameworkCore;

namespace Checkout;

public sealed class Stock
{
    public int TenantId { get; set; }
    public int WarehouseId { get; set; }
    public int SkuId { get; set; }
    public int Available { get; set; }
}

public sealed class Reservation
{
    public int TenantId { get; set; }
    public Guid RequestId { get; set; }
    public int WarehouseId { get; set; }
    public int SkuId { get; set; }
    public int Quantity { get; set; }
}

public sealed class CheckoutDb(DbContextOptions<CheckoutDb> options) : DbContext(options)
{
    public DbSet<Stock> Stock => Set<Stock>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Stock>().ToTable("stock").HasKey(s => new { s.TenantId, s.WarehouseId, s.SkuId });
        model.Entity<Reservation>().ToTable("reservation").HasKey(r => new { r.TenantId, r.RequestId });
    }
}

public sealed record Hold(int TenantId, Guid RequestId, int WarehouseId, int SkuId, int Quantity);
public enum HoldResult { Accepted, OutOfStock, RequestIdConflict }

public sealed class ReservationService(CheckoutDb db)
{
    public async Task<HoldResult> Reserve(Hold request, CancellationToken ct)
    {
        if (request.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Quantity));

        var previous = await db.Reservations.FindAsync([request.TenantId, request.RequestId], ct);
        if (previous is not null)
        {
            return previous.WarehouseId == request.WarehouseId && previous.SkuId == request.SkuId
                && previous.Quantity == request.Quantity
                ? HoldResult.Accepted : HoldResult.RequestIdConflict;
        }

        var stock = await db.Stock.SingleOrDefaultAsync(s => s.TenantId == request.TenantId
            && s.WarehouseId == request.WarehouseId && s.SkuId == request.SkuId, ct);
        if (stock is null || stock.Available < request.Quantity)
            return HoldResult.OutOfStock;

        stock.Available -= request.Quantity;
        db.Reservations.Add(new Reservation {
            TenantId = request.TenantId, RequestId = request.RequestId, WarehouseId = request.WarehouseId,
            SkuId = request.SkuId, Quantity = request.Quantity
        });
        await db.SaveChangesAsync(ct);
        return HoldResult.Accepted;
    }
}
