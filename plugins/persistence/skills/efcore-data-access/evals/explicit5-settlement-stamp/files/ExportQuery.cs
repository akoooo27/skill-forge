using Microsoft.EntityFrameworkCore;

namespace Settlement;

public sealed class SettlementRow
{
    public long Id { get; set; }
    public int DeskId { get; set; }
    public DateTime PostedUtc { get; set; }
    public long Cents { get; set; }
}

public sealed class SettlementDb(DbContextOptions<SettlementDb> options) : DbContext(options)
{
    public DbSet<SettlementRow> Rows => Set<SettlementRow>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var row = modelBuilder.Entity<SettlementRow>();
        row.ToTable("posting");
        row.Property(x => x.Id).HasColumnName("id");
        row.Property(x => x.DeskId).HasColumnName("desk_id");
        row.Property(x => x.PostedUtc).HasColumnName("posted_utc")
            .HasColumnType("timestamp with time zone");
        row.Property(x => x.Cents).HasColumnName("cents");
        row.HasIndex(x => new { x.DeskId, x.PostedUtc });
    }
}

public sealed class ExportQuery(SettlementDb db)
{
    public Task<long> TotalAsync(int deskId, DateOnly requestedDay,
        CancellationToken cancellationToken)
    {
        var midnight = requestedDay.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return db.Rows.Where(x => x.DeskId == deskId && x.PostedUtc.Date == midnight)
            .SumAsync(x => x.Cents, cancellationToken);
    }
}
