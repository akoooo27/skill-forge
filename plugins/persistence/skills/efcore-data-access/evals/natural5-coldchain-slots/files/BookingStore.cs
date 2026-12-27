using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Capacity;

public sealed class ColdRoom
{
    public int Id { get; set; }
    public int MaxBookings { get; set; }
}

public sealed class Booking
{
    public Guid RequestId { get; set; }
    public int RoomId { get; set; }
}

public sealed class CapacityDb(DbContextOptions<CapacityDb> options) : DbContext(options)
{
    public DbSet<ColdRoom> Rooms => Set<ColdRoom>();
    public DbSet<Booking> Bookings => Set<Booking>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>().HasKey(b => b.RequestId);
        modelBuilder.Entity<Booking>().HasIndex(b => b.RoomId);
        modelBuilder.Entity<Booking>().HasOne<ColdRoom>().WithMany()
            .HasForeignKey(b => b.RoomId);
    }
}

public enum BookingResult { Accepted, RoomFull, UnknownRoom, RequestIdConflict }

public sealed class BookingStore(IDbContextFactory<CapacityDb> factory)
{
    public async Task<BookingResult> ReserveAsync(
        int roomId, Guid requestId, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted, cancellationToken);

        var prior = await db.Bookings.FindAsync([requestId], cancellationToken);
        if (prior is not null)
            return prior.RoomId == roomId ? BookingResult.Accepted : BookingResult.RequestIdConflict;

        var room = await db.Rooms.SingleOrDefaultAsync(r => r.Id == roomId, cancellationToken);
        if (room is null)
            return BookingResult.UnknownRoom;
        if (await db.Bookings.CountAsync(b => b.RoomId == roomId, cancellationToken) >= room.MaxBookings)
            return BookingResult.RoomFull;

        db.Bookings.Add(new Booking { RoomId = roomId, RequestId = requestId });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return BookingResult.Accepted;
    }
}
