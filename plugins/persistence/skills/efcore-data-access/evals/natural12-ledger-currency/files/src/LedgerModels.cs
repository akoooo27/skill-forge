using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Ledger;

public sealed class Route
{
    public int Id { get; set; }
    public string CurrencyCode { get; set; } = null!;
}

public sealed class LedgerEntry
{
    public long Id { get; set; }
    public int RouteId { get; set; }
    public long AmountMinor { get; set; }
    public string CurrencyCode { get; set; } = null!;
}

public sealed class LedgerDb(DbContextOptions<LedgerDb> options) : DbContext(options)
{
    public DbSet<LedgerEntry> Entries => Set<LedgerEntry>();
    public DbSet<Route> Routes => Set<Route>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Route>().ToTable("SettlementRoute");
        model.Entity<Route>().Property(r => r.CurrencyCode).HasColumnType("char(3)").IsRequired();
        model.Entity<LedgerEntry>().ToTable("LedgerEntry");
        model.Entity<LedgerEntry>().Property(e => e.CurrencyCode).HasColumnType("char(3)").IsRequired();
        model.Entity<LedgerEntry>().HasOne<Route>().WithMany().HasForeignKey(e => e.RouteId);
    }
}

public sealed class PostingService(LedgerDb db)
{
    public async Task<long> Post(int routeId, long amountMinor, CancellationToken ct)
    {
        var currency = await db.Routes.Where(r => r.Id == routeId)
            .Select(r => r.CurrencyCode).SingleAsync(ct);
        var entry = new LedgerEntry { RouteId = routeId, AmountMinor = amountMinor, CurrencyCode = currency };
        db.Entries.Add(entry);
        await db.SaveChangesAsync(ct);
        return entry.Id;
    }
}

public sealed class AddLedgerCurrency : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.AddColumn<string>("CurrencyCode", "LedgerEntry", type: "char(3)",
            nullable: false, defaultValue: "USD");
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropColumn("CurrencyCode", "LedgerEntry");
    }
}
