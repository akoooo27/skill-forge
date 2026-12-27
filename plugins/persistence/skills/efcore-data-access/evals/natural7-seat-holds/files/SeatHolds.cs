using Microsoft.EntityFrameworkCore;

namespace Ferry.Booking;

public sealed class Sailing
{
    public long Id { get; set; }
    public int SeatsLeft { get; set; }
}

public sealed class SeatHold
{
    public Guid Id { get; set; }
    public long SailingId { get; set; }
    public int Quantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class BookingDb(DbContextOptions<BookingDb> options) : DbContext(options)
{
    public DbSet<Sailing> Sailings => Set<Sailing>();
    public DbSet<SeatHold> SeatHolds => Set<SeatHold>();
}

public enum HoldResult { Held, Unavailable }

public sealed class HoldService(BookingDb db, TimeProvider clock)
{
    public async Task<HoldResult> HoldAsync(
        long sailingId, int quantity, CancellationToken cancellationToken)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        var sailing = await db.Sailings.SingleOrDefaultAsync(
            s => s.Id == sailingId, cancellationToken);

        if (sailing is null || sailing.SeatsLeft < quantity)
            return HoldResult.Unavailable;

        sailing.SeatsLeft -= quantity;
        db.SeatHolds.Add(new SeatHold
        {
            Id = Guid.NewGuid(),
            SailingId = sailingId,
            Quantity = quantity,
            CreatedAt = clock.GetUtcNow()
        });
        await db.SaveChangesAsync(cancellationToken);
        return HoldResult.Held;
    }
}
