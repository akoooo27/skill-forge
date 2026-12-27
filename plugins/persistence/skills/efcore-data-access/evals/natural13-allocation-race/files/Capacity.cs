using Microsoft.EntityFrameworkCore;

namespace ColdChain.Booking;

public sealed class Site
{
    public int Id { get; set; }
    public int PalletLimit { get; set; }
}

public sealed class Reservation
{
    public long Id { get; set; }
    public int SiteId { get; set; }
    public Guid RequestId { get; set; }
    public int Pallets { get; set; }
    public bool Released { get; set; }
}

public sealed class BookingDb(DbContextOptions<BookingDb> options) : DbContext(options)
{
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Reservation>().HasIndex(r => r.RequestId).IsUnique();
        model.Entity<Reservation>().HasIndex(r => new { r.SiteId, r.Released });
    }
}

public sealed class CapacityService(BookingDb db)
{
    public async Task<long?> TryReserve(
        int siteId, Guid requestId, int pallets, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var earlier = await db.Reservations.SingleOrDefaultAsync(
            r => r.RequestId == requestId, cancellationToken);
        if (earlier is not null)
            return earlier.Id;

        var limit = await db.Sites.Where(s => s.Id == siteId)
            .Select(s => s.PalletLimit).SingleAsync(cancellationToken);
        var reserved = await db.Reservations.Where(r => r.SiteId == siteId && !r.Released)
            .SumAsync(r => r.Pallets, cancellationToken);
        if (pallets > limit - reserved)
            return null;

        var reservation = new Reservation { SiteId = siteId, RequestId = requestId, Pallets = pallets };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return reservation.Id;
    }
}
