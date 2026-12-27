using Microsoft.EntityFrameworkCore;

namespace Harbor.Payouts;

public sealed class Remittance
{
    public long Id { get; set; }
    public string? BankReference { get; set; }
    public string? BankReferenceOrigin { get; set; }
}

public sealed class PayoutDb(DbContextOptions<PayoutDb> options) : DbContext(options)
{
    public DbSet<Remittance> Remittances => Set<Remittance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Remittance>(r =>
        {
            r.ToTable("Remittances");
            r.Property(x => x.BankReference).HasMaxLength(40);
            r.Property(x => x.BankReferenceOrigin).HasMaxLength(16);
        });
    }
}

public sealed class RemittanceWriter(PayoutDb db)
{
    public async Task StoreAsync(long id, string? reference, string? origin, CancellationToken ct)
    {
        var row = await db.Remittances.SingleAsync(x => x.Id == id, ct);
        row.BankReference = reference;
        row.BankReferenceOrigin = origin;
        await db.SaveChangesAsync(ct);
    }
}
