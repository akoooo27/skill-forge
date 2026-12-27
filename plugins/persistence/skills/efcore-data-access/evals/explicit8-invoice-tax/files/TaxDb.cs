using Microsoft.EntityFrameworkCore;

public sealed class TaxDb(DbContextOptions<TaxDb> options) : DbContext(options)
{
    public DbSet<TaxLine> TaxLines => Set<TaxLine>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<TaxLine>().HasKey(l => new { l.TenantId, l.InvoiceNo, l.LineNo });
        model.Entity<TaxLine>().Property(l => l.UnroundedTax).HasPrecision(18, 6);
    }
}

public sealed record TaxLine(Guid TenantId, long InvoiceNo, int LineNo, decimal UnroundedTax);
