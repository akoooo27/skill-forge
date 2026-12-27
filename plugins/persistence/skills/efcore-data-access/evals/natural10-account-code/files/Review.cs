using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

public sealed class Account
{
    public long Id { get; set; }
    public string AccountCode { get; set; } = "";
}

public sealed class AccountsDb(DbContextOptions<AccountsDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Account>().Property(x => x.AccountCode)
            .HasColumnName("BillingCode").HasMaxLength(30).IsRequired();
        model.Entity<Account>().HasIndex(x => x.AccountCode).IsUnique();
    }
}

public sealed class RenameAccountCode : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.RenameColumn("AccountCode", "Accounts", "BillingCode");
        migration.RenameIndex(name: "IX_Accounts_AccountCode", table: "Accounts",
            newName: "IX_Accounts_BillingCode");
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.RenameColumn("BillingCode", "Accounts", "AccountCode");
        migration.RenameIndex(name: "IX_Accounts_BillingCode", table: "Accounts",
            newName: "IX_Accounts_AccountCode");
    }
}
