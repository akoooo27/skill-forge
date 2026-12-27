using Microsoft.EntityFrameworkCore;

sealed class Dispatch {
    public long Id { get; set; }
    public Guid TenantId { get; set; }
    public string? ExternalKey { get; set; }
    public DateTime CreatedAt { get; set; }
}

sealed class ShippingDb(DbContextOptions<ShippingDb> options) : DbContext(options) {
    public DbSet<Dispatch> Dispatches => Set<Dispatch>();
    protected override void OnModelCreating(ModelBuilder b) {
        b.Entity<Dispatch>().Property(x => x.ExternalKey).HasMaxLength(80);
    }
}

static class NextImporter {
    public static async Task Save(ShippingDb db, Guid tenant, string sourceId) {
        db.Dispatches.Add(new Dispatch {
            TenantId = tenant, ExternalKey = "partner:" + sourceId, CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }
}
