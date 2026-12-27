using Microsoft.EntityFrameworkCore;

namespace Dovetail.Reconciliation;

public enum ReceiptStatus { Provisional, Posted, Voided }

public sealed class Receipt
{
    public long Id { get; set; }
    public long MerchantId { get; set; }
    public DateTime PostedUtc { get; set; }
    public ReceiptStatus Status { get; set; }
    public string Currency { get; set; } = "";
    public long NetMinorUnits { get; set; }
}

public sealed class ReconDb(DbContextOptions<ReconDb> options) : DbContext(options)
{
    public DbSet<Receipt> Receipts => Set<Receipt>();
}

public sealed record CurrencyTotal(string Currency, long NetMinorUnits, long ReceiptCount);

public sealed class DailyReconciliation(ReconDb db)
{
    public async Task<IReadOnlyList<CurrencyTotal>> ReadAsync(
        long merchantId, DateOnly day, CancellationToken cancellationToken)
    {
        var startUtc = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var endUtc = startUtc.AddDays(1);
        return await db.Receipts
            .Where(r => r.MerchantId == merchantId && r.Status == ReceiptStatus.Posted &&
                r.PostedUtc >= startUtc && r.PostedUtc < endUtc)
            .GroupBy(r => r.Currency)
            .Select(g => new CurrencyTotal(g.Key, g.Sum(r => r.NetMinorUnits), g.LongCount()))
            .OrderBy(x => x.Currency)
            .ToListAsync(cancellationToken);
    }
}
