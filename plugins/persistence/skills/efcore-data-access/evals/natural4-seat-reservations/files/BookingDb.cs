using Microsoft.EntityFrameworkCore;
public sealed class Workshop {
    public long Id { get; set; }
    public int TenantId { get; set; }
    public int Capacity { get; set; }
    public int Allocated { get; set; }
    public byte[] Stamp { get; set; } = null!;
}
public sealed class Reservation {
    public Guid Id { get; set; }
    public int TenantId { get; set; }
    public string RequestKey { get; set; } = "";
    public long WorkshopId { get; set; }
    public int Quantity { get; set; }
}
public sealed class BookingDb(DbContextOptions<BookingDb> options) : DbContext(options) {
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    protected override void OnModelCreating(ModelBuilder b) {
        b.Entity<Workshop>().HasKey(w => w.Id);
        b.Entity<Workshop>().Property(w => w.Stamp).IsRowVersion();
        b.Entity<Reservation>().HasKey(r => r.Id);
        b.Entity<Reservation>().HasIndex(r => new { r.TenantId, r.RequestKey }).IsUnique();
        b.Entity<Reservation>().Property(r => r.RequestKey).HasMaxLength(80);
    }
}
