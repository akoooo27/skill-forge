using Microsoft.EntityFrameworkCore;

namespace Transit.Reporting;

public sealed class Delivery
{
    public long Id { get; set; }
    public int CarrierId { get; set; }
    public DateTime CompletedUtc { get; set; }
    public int MinutesLate { get; set; }
    public bool IsMedical { get; set; }
}

public sealed class DeliveryDb(DbContextOptions<DeliveryDb> options) : DbContext(options)
{
    public DbSet<Delivery> Deliveries => Set<Delivery>();
}

public sealed record ExceptionRow(long DeliveryId, int CarrierId, long Priority);

public sealed class DailyExport(DeliveryDb db)
{
    private static long Priority(Delivery d) =>
        (long)d.MinutesLate + (d.IsMedical ? 120L : 0L);

    public Task<List<ExceptionRow>> Build(
        DateTime startUtc, DateTime endUtc, CancellationToken cancellationToken) =>
        db.Deliveries.Where(d => d.CompletedUtc >= startUtc && d.CompletedUtc < endUtc)
            .Where(d => Priority(d) >= 90)
            .GroupBy(d => d.CarrierId)
            .SelectMany(group => group.OrderByDescending(d => Priority(d))
                .ThenBy(d => d.Id).Take(3))
            .Select(d => new ExceptionRow(d.Id, d.CarrierId, Priority(d)))
            .ToListAsync(cancellationToken);
}
