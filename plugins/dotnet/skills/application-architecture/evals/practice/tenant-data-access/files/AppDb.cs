public sealed class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Invoice>().HasIndex(x => new { x.TenantId, x.CreatedAt });
    }
}
public sealed class Invoice { public long Id { get; set; } public Guid TenantId { get; set; } public DateTime CreatedAt { get; set; } public string State { get; set; } = ""; public decimal Total { get; set; } }
