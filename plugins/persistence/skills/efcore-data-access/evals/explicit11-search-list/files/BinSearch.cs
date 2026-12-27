using Microsoft.EntityFrameworkCore;

namespace Inventory;

public sealed class Bin
{
    public long Id { get; set; }
    public int TenantId { get; set; }
    public int WarehouseId { get; set; }
    public string Label { get; set; } = "";
}

public sealed class InventoryDb(DbContextOptions<InventoryDb> options) : DbContext(options)
{
    public DbSet<Bin> Bins => Set<Bin>();
}

public sealed record BinResult(long Id, string Label);

public sealed class BinSearch(InventoryDb db)
{
    public async Task<IReadOnlyList<BinResult>> SearchAsync(
        int tenant, int[] requestedWarehouses, CancellationToken ct)
    {
        var ids = requestedWarehouses.Distinct().ToArray();
        if (ids.Length == 0)
            return Array.Empty<BinResult>();
        if (ids.Length > 900)
            throw new ArgumentException("Search is limited to 900 warehouses.");

        return await db.Bins.AsNoTracking()
            .Where(x => x.TenantId == tenant && ids.Contains(x.WarehouseId))
            .OrderBy(x => x.Id)
            .Select(x => new BinResult(x.Id, x.Label))
            .ToListAsync(ct);
    }
}

public static class Provider
{
    public static DbContextOptions<InventoryDb> Options(string connectionString) =>
        new DbContextOptionsBuilder<InventoryDb>().UseSqlServer(connectionString).Options;
}
