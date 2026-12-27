using Microsoft.EntityFrameworkCore;

namespace Billing;

public sealed class Invoice
{
    public long Id { get; set; }
    public int OrgId { get; set; }
    public string PartnerReference { get; set; } = "";
}

public sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>(b =>
        {
            b.Property(i => i.PartnerReference).HasColumnName("TaxRef").HasMaxLength(80);
            b.HasIndex(i => new { i.OrgId, i.PartnerReference }).IsUnique();
        });
    }
}

public sealed class ReceiptReader(BillingDb db)
{
    public Task<Invoice?> GetAsync(int org, string reference, CancellationToken ct) =>
        db.Invoices.AsNoTracking().SingleOrDefaultAsync(
            i => i.OrgId == org && i.PartnerReference == reference, ct);
}
