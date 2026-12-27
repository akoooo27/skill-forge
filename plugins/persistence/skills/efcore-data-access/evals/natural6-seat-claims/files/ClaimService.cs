using Microsoft.EntityFrameworkCore;

namespace WorkshopBooking;

public sealed class ClaimService(BookingDb db)
{
    public async Task<ClaimResult> PostAsync(
        long workshopId, string requestKey, int seats, CancellationToken ct)
    {
        if (seats is < 1 or > 8 || string.IsNullOrWhiteSpace(requestKey))
            return ClaimResult.Invalid;

        var previous = await db.Claims.AsNoTracking().SingleOrDefaultAsync(
            x => x.WorkshopId == workshopId && x.RequestKey == requestKey, ct);
        if (previous is not null)
            return previous.Seats == seats ? ClaimResult.Success : ClaimResult.KeyConflict;

        var workshop = await db.Workshops.SingleOrDefaultAsync(x => x.Id == workshopId, ct);
        if (workshop is null)
            return ClaimResult.Missing;
        if (workshop.ReservedSeats + seats > workshop.Capacity)
            return ClaimResult.Full;

        workshop.ReservedSeats += seats;
        db.Claims.Add(new Claim { WorkshopId = workshopId, RequestKey = requestKey, Seats = seats });
        await db.SaveChangesAsync(ct);
        return ClaimResult.Success;
    }
}

public sealed class BookingDb(DbContextOptions<BookingDb> options) : DbContext(options)
{
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Claim>().Property(x => x.RequestKey).HasMaxLength(64);
        model.Entity<Claim>().HasIndex(x => new { x.WorkshopId, x.RequestKey }).IsUnique();
        model.Entity<Claim>().HasOne<Workshop>().WithMany().HasForeignKey(x => x.WorkshopId);
    }
}

public sealed class Workshop
{
    public long Id { get; set; }
    public int Capacity { get; set; }
    public int ReservedSeats { get; set; }
}

public sealed class Claim
{
    public long Id { get; set; }
    public long WorkshopId { get; set; }
    public string RequestKey { get; set; } = "";
    public int Seats { get; set; }
}

public enum ClaimResult { Invalid, Success, KeyConflict, Missing, Full }
