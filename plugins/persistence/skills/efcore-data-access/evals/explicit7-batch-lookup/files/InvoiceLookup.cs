using Microsoft.EntityFrameworkCore;

namespace Lightwell.Billing;

public sealed class Invoice
{
    public int TenantId { get; set; }
    public long InvoiceNo { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = "";
    public string LedgerNotes { get; set; } = "";
}

public sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Invoice>().HasKey(x => new { x.TenantId, x.InvoiceNo });
}

public sealed record InvoiceSummary(long InvoiceNo, decimal Total, string Currency);

public sealed class InvoiceLookup(BillingDb db)
{
    public async Task<IReadOnlyList<InvoiceSummary>> FindAsync(
        int tenantId, IReadOnlyList<long> invoiceNumbers, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(invoiceNumbers);
        if (invoiceNumbers.Count > 128)
            throw new ArgumentOutOfRangeException(nameof(invoiceNumbers));

        var keys = invoiceNumbers.Distinct().ToArray();
        if (keys.Length == 0)
            return Array.Empty<InvoiceSummary>();

        return await db.Invoices.AsNoTracking()
            .Where(i => i.TenantId == tenantId && keys.Contains(i.InvoiceNo))
            .OrderBy(i => i.InvoiceNo)
            .Select(i => new InvoiceSummary(i.InvoiceNo, i.Total, i.Currency))
            .ToListAsync(ct);
    }
}
