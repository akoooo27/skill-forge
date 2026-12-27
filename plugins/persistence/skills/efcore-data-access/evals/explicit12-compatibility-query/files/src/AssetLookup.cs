using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Assets;

public static class AssetRegistration
{
    public static void AddAssetData(IServiceCollection services, string connectionString)
    {
        services.AddDbContextPool<AssetDb>(options => options.UseSqlServer(connectionString));
        services.AddScoped<AssetLookup>();
    }
}

public sealed class Asset
{
    public long Id { get; set; }
    public int TenantId { get; set; }
    public string DisplayName { get; set; } = "";
}

public sealed class AssetDb(DbContextOptions<AssetDb> options) : DbContext(options)
{
    public DbSet<Asset> Assets => Set<Asset>();
}

public sealed record AssetRow(long Id, string DisplayName);

public sealed class AssetLookup(AssetDb db)
{
    public async Task<IReadOnlyList<AssetRow>> ForIds(int tenantId, long[] ids, CancellationToken ct)
    {
        if (ids.Length > 200)
            throw new ArgumentOutOfRangeException(nameof(ids));
        if (ids.Length == 0)
            return [];

        return await db.Assets.AsNoTracking()
            .Where(a => a.TenantId == tenantId && ids.Contains(a.Id))
            .OrderBy(a => a.Id)
            .Select(a => new AssetRow(a.Id, a.DisplayName))
            .ToListAsync(ct);
    }
}
