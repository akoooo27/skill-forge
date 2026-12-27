using Microsoft.EntityFrameworkCore;

namespace LarkspurProcurement.Finance;

public sealed class Vendor
{
    public int TenantId { get; set; }
    public int Id { get; set; }
    public bool Active { get; set; }
    public required string Name { get; set; }
}

public sealed class Payment
{
    public long Id { get; set; }
    public int TenantId { get; set; }
    public int VendorId { get; set; }
    public Vendor Vendor { get; set; } = null!;
    public DateTime PostedUtc { get; set; }
    public decimal Amount { get; set; }
}

public sealed class ProcurementDb(
    DbContextOptions<ProcurementDb> options, AuthenticatedTenant tenant) : DbContext(options)
{
    public int TenantId => tenant.Id;
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Vendor>().HasKey(vendor => new { vendor.TenantId, vendor.Id });
        model.Entity<Vendor>().HasQueryFilter(vendor => vendor.TenantId == TenantId && vendor.Active);
        model.Entity<Payment>().HasQueryFilter(payment => payment.TenantId == TenantId);
        model.Entity<Payment>().HasOne(payment => payment.Vendor).WithMany()
            .HasForeignKey(payment => new { payment.TenantId, payment.VendorId })
            .IsRequired();
    }
}

public sealed record LedgerRow(long Id, string VendorName, decimal Amount);

public sealed class LedgerExport(ProcurementDb db)
{
    public async Task<(int Count, List<LedgerRow> Rows)> GetAsync(
        DateTime fromUtc, DateTime toUtc, CancellationToken ct)
    {
        var period = db.Payments.Where(row => row.PostedUtc >= fromUtc && row.PostedUtc < toUtc);
        var count = await period.CountAsync(ct);
        var rows = await period.OrderBy(row => row.Id)
            .Select(row => new LedgerRow(row.Id, row.Vendor.Name, row.Amount))
            .ToListAsync(ct);
        return (count, rows);
    }
}
