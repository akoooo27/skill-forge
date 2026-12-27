using Microsoft.EntityFrameworkCore;

enum HoldState { Active = 0, Confirmed = 1, Expired = 2 }
sealed class Hold {
    public long Id { get; set; }
    public HoldState State { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public int Quantity { get; set; }
    public long BinId { get; set; }
}
sealed class StockBin {
    public long Id { get; set; }
    public int Reserved { get; set; }
}
sealed class OutboxMessage {
    public string Id { get; set; } = "";
    public string Payload { get; set; } = "";
}
sealed class WarehouseDb(DbContextOptions<WarehouseDb> options) : DbContext(options) {
    public DbSet<Hold> Holds => Set<Hold>();
    public DbSet<StockBin> Bins => Set<StockBin>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder b) {
        b.Entity<OutboxMessage>().ToTable("Outbox");
        b.Entity<OutboxMessage>().Property(x => x.Id).HasMaxLength(80);
    }
}
