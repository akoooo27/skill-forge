using Microsoft.EntityFrameworkCore;

namespace Kiosk;

public sealed class Drawer
{
    public int Id { get; set; }
    public string State { get; set; } = "Open";
    public int CountedCents { get; set; }
    public string? ReceiptLabel { get; set; }
}

public sealed class CloseReceipt
{
    public int DrawerId { get; set; }
    public Guid CommandId { get; set; }
    public int CountedCents { get; set; }
}

public sealed class KioskDb(DbContextOptions<KioskDb> options) : DbContext(options)
{
    public DbSet<Drawer> Drawers => Set<Drawer>();
    public DbSet<CloseReceipt> Receipts => Set<CloseReceipt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CloseReceipt>().HasKey(r => r.DrawerId);
        modelBuilder.Entity<CloseReceipt>().HasOne<Drawer>().WithOne()
            .HasForeignKey<CloseReceipt>(r => r.DrawerId);
    }
}

public sealed class DrawerCloser(KioskDb db)
{
    public async Task<bool> CloseAsync(int drawerId, int countedCents, Guid commandId,
        CancellationToken cancellationToken)
    {
        var drawer = await db.Drawers.SingleOrDefaultAsync(d => d.Id == drawerId, cancellationToken);
        if (drawer is null || drawer.State != "Open")
            return false;

        await db.Drawers.Where(d => d.Id == drawerId)
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(d => d.State, "Closed")
                .SetProperty(d => d.CountedCents, countedCents), cancellationToken);

        drawer.ReceiptLabel = $"Drawer {drawerId} / command {commandId:N}";
        db.Drawers.Update(drawer);
        db.Receipts.Add(new CloseReceipt
        {
            DrawerId = drawerId, CommandId = commandId, CountedCents = countedCents
        });

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
