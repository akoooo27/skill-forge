using Microsoft.EntityFrameworkCore;

namespace Payouts;

public sealed class Payout
{
    public long Id { get; set; }
    public int MerchantId { get; set; }
    public DateTime CompletedAtUtc { get; set; }
    public long NetMinor { get; set; }
    public List<DeliveryAttempt> Attempts { get; set; } = [];
}

public sealed class DeliveryAttempt
{
    public long Id { get; set; }
    public long PayoutId { get; set; }
    public bool Succeeded { get; set; }
}

public sealed class PayoutDb(DbContextOptions<PayoutDb> options) : DbContext(options)
{
    public DbSet<Payout> Payouts => Set<Payout>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Payout>().ToTable("payout");
        model.Entity<DeliveryAttempt>().ToTable("delivery_attempt");
        model.Entity<Payout>().Property(p => p.CompletedAtUtc).HasColumnType("timestamptz");
        model.Entity<Payout>().HasMany(p => p.Attempts).WithOne().HasForeignKey(a => a.PayoutId);
    }
}

public sealed record PayoutRow(long PayoutId, DateTime CompletedAtUtc, long NetMinor);

public sealed class PayoutBrowser(PayoutDb db)
{
    public async Task<IReadOnlyList<PayoutRow>> Browse(int merchantId, DateTime fromUtc,
        DateTime toUtc, DateTime? beforeUtc, CancellationToken ct)
    {
        var payouts = await db.Payouts.AsNoTracking().Where(p => p.MerchantId == merchantId)
            .Include(p => p.Attempts).ToListAsync(ct);

        return payouts.Where(p => p.CompletedAtUtc >= fromUtc && p.CompletedAtUtc < toUtc)
            .Where(p => !beforeUtc.HasValue || p.CompletedAtUtc < beforeUtc.Value)
            .Where(p => p.Attempts.Any(a => a.Succeeded))
            .OrderByDescending(p => p.CompletedAtUtc).ThenByDescending(p => p.Id)
            .Take(100)
            .Select(p => new PayoutRow(p.Id, p.CompletedAtUtc, p.NetMinor))
            .ToList();
    }
}
