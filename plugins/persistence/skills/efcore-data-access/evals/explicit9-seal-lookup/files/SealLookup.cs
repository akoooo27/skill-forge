using Microsoft.EntityFrameworkCore;

namespace SealService;

public sealed class SealDb(DbContextOptions<SealDb> options) : DbContext(options)
{
    public DbSet<SealRecord> Seals => Set<SealRecord>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var seal = model.Entity<SealRecord>();
        seal.ToTable("Seals");
        seal.HasKey(s => new { s.AccountId, s.SealNumber });
    }
}

public sealed class SealRecord
{
    public int AccountId { get; set; }
    public long SealNumber { get; set; }
    public int Condition { get; set; }
    public DateTime VerifiedUtc { get; set; }
}

public sealed record SealView(long SealNumber, int Condition, DateTime VerifiedUtc);

public sealed class SealLookup(IDbContextFactory<SealDb> contexts)
{
    private static readonly Func<SealDb, int, long, IAsyncEnumerable<SealView>> Lookup =
        EF.CompileAsyncQuery((SealDb db, int accountId, long sealNumber) =>
            db.Seals.AsNoTracking()
                .Where(seal => seal.AccountId == accountId && seal.SealNumber == sealNumber)
                .Select(seal => new SealView(seal.SealNumber, seal.Condition, seal.VerifiedUtc))
                .Take(1));

    public async Task<SealView?> Find(int authorizedAccountId, long sealNumber, CancellationToken stop)
    {
        await using var db = await contexts.CreateDbContextAsync(stop);
        await using var rows = Lookup(db, authorizedAccountId, sealNumber).GetAsyncEnumerator(stop);
        return await rows.MoveNextAsync() ? rows.Current : null;
    }
}
