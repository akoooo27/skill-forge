using Microsoft.EntityFrameworkCore;

public sealed class WalletDb(DbContextOptions<WalletDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<TransferEntry> TransferEntries => Set<TransferEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TransferEntry>().HasOne<Account>().WithMany()
            .HasForeignKey(entry => entry.FromAccountId);
        modelBuilder.Entity<TransferEntry>().HasOne<Account>().WithMany()
            .HasForeignKey(entry => entry.ToAccountId);
    }
}

public sealed class Account
{
    public int Id { get; set; }
    public int BalanceCents { get; set; }
}

public sealed class TransferEntry
{
    public int Id { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public int AmountCents { get; set; }
}

public enum TransferOutcome { Completed, Rejected }
