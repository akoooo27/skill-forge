public sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Payment> Payments => Set<Payment>();
}
public sealed class Payment { public long Id { get; set; } public string ProviderId { get; set; } = ""; public string Status { get; set; } = "Pending"; public string CustomerEmail { get; set; } = ""; }
