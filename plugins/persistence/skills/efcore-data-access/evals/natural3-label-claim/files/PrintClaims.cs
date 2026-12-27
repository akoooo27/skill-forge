using Microsoft.EntityFrameworkCore;

namespace HarbourPaper.Fulfilment;

public enum PrintState { Pending, Claimed, Printed }
public enum ClaimResult { Claimed, AlreadyTaken }

public sealed class PrintJob
{
    public long Id { get; set; }
    public PrintState State { get; set; }
    public string? Station { get; set; }
    public byte[] Version { get; set; } = [];
}

public sealed class PrintClaimEvent
{
    public long Id { get; set; }
    public long PrintJobId { get; set; }
    public required string Station { get; set; }
}

public sealed class ShippingDb(DbContextOptions<ShippingDb> options) : DbContext(options)
{
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<PrintClaimEvent> PrintClaimEvents => Set<PrintClaimEvent>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<PrintJob>().Property(job => job.Version).IsRowVersion();
        model.Entity<PrintClaimEvent>().HasOne<PrintJob>().WithMany()
            .HasForeignKey(entry => entry.PrintJobId);
    }
}

// A request or a sweep item gets its own ShippingDb instance.
public sealed class PrintClaims(ShippingDb db)
{
    public async Task<ClaimResult> ClaimFromConsole(long id, string station, CancellationToken ct)
    {
        var job = await db.PrintJobs.SingleAsync(job => job.Id == id, ct);
        if (job.State != PrintState.Pending)
            return ClaimResult.AlreadyTaken;

        job.State = PrintState.Claimed;
        job.Station = station;
        db.PrintClaimEvents.Add(new() { PrintJobId = id, Station = station });

        try
        {
            await db.SaveChangesAsync(ct);
            return ClaimResult.Claimed;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ClaimResult.AlreadyTaken;
        }
    }

    // This ID is supplied by a scan for old Pending jobs earlier in the sweep.
    public async Task ClaimFromSweep(long id, string station, CancellationToken ct)
    {
        await db.PrintJobs.Where(job => job.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(job => job.State, PrintState.Claimed)
                .SetProperty(job => job.Station, station), ct);

        db.PrintClaimEvents.Add(new() { PrintJobId = id, Station = station });
        await db.SaveChangesAsync(ct);
    }
}
