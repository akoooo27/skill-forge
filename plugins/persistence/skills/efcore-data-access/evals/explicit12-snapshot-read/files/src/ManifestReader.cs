using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Manifests;

public sealed class Manifest
{
    public long Id { get; set; }
    public int HubId { get; set; }
    public DateTime PromisedUtc { get; set; }
    public int StopTotal { get; set; }
    public List<ManifestStop> Stops { get; set; } = [];
    public List<ManifestNote> Notes { get; set; } = [];
}

public sealed class ManifestStop
{
    public long Id { get; set; }
    public long ManifestId { get; set; }
}

public sealed class ManifestNote
{
    public long Id { get; set; }
    public long ManifestId { get; set; }
}

public sealed class ManifestDb(DbContextOptions<ManifestDb> options) : DbContext(options)
{
    public DbSet<Manifest> Manifests => Set<Manifest>();

    public static DbContextOptions<ManifestDb> BuildOptions(string connectionString) =>
        new DbContextOptionsBuilder<ManifestDb>()
            .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure())
            .Options;

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Manifest>().HasMany(m => m.Stops).WithOne().HasForeignKey(s => s.ManifestId);
        model.Entity<Manifest>().HasMany(m => m.Notes).WithOne().HasForeignKey(n => n.ManifestId);
    }
}

public sealed class ManifestReader(IDbContextFactory<ManifestDb> factory)
{
    public async Task<IReadOnlyList<Manifest>> Page(int hubId, int offset, CancellationToken ct)
    {
        await using var strategyDb = await factory.CreateDbContextAsync(ct);
        var strategy = strategyDb.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(ct);
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Snapshot, ct);
            var items = await db.Manifests.AsNoTracking().AsSplitQuery()
                .Where(m => m.HubId == hubId)
                .OrderBy(m => m.PromisedUtc).ThenBy(m => m.Id)
                .Skip(offset).Take(25)
                .Include(m => m.Stops).Include(m => m.Notes)
                .ToListAsync(ct);
            await tx.CommitAsync(ct);
            return items;
        });
    }
}
