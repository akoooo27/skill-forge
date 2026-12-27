using Microsoft.EntityFrameworkCore;

public sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        if (!builder.IsConfigured)
            throw new InvalidOperationException("Obtain options from the tenant factory.");
    }
}

public static class TenantFactory
{
    public static BillingDb Open(string connectionString)
        => new(new DbContextOptionsBuilder<BillingDb>()
            .UseSqlServer(connectionString).Options);
}

public sealed class Invoice
{
    public long Id { get; set; }
    public string Currency { get; set; } = "";
}

public sealed class Search(BillingDb db)
{
    public Task<List<long>> Find(string[] selectedCurrencies, CancellationToken ct)
        => db.Invoices.Where(x => selectedCurrencies.Contains(x.Currency))
            .OrderBy(x => x.Id).Select(x => x.Id).Take(500).ToListAsync(ct);
}
