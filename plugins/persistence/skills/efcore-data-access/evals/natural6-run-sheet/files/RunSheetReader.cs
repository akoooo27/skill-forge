using System.Data;
using Microsoft.EntityFrameworkCore;

namespace YardOperations;

public sealed class RunSheetReader(IDbContextFactory<YardDb> factory)
{
    public async Task<RunCard[]> ReadAsync(long yardId, int offset, CancellationToken ct)
    {
        await using var bootstrap = await factory.CreateDbContextAsync(ct);
        var strategy = bootstrap.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async token =>
        {
            await using var db = await factory.CreateDbContextAsync(token);
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
            var runs = await db.Runs.AsNoTracking().AsSplitQuery()
                .Where(r => r.YardId == yardId)
                .OrderBy(r => r.DepartureUtc)
                .ThenBy(r => r.Id)
                .Skip(offset)
                .Take(30)
                .Include(r => r.Stops)
                .Include(r => r.Memos)
                .ToListAsync(token);

            var cards = runs.Select(r => new RunCard(
                r.Id, r.DepartureUtc,
                r.Stops.OrderBy(s => s.Sequence).Select(s => s.Location).ToArray(),
                r.Memos.OrderBy(m => m.Id).Select(m => m.Content).ToArray())).ToArray();
            await tx.CommitAsync(token);
            return cards;
        }, ct);
    }
}

public sealed record RunCard(long RunId, DateTime DepartureUtc, string[] Stops, string[] Memos);

public sealed class YardDb(DbContextOptions<YardDb> options) : DbContext(options)
{
    public DbSet<Run> Runs => Set<Run>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Run>().HasMany(r => r.Stops).WithOne().HasForeignKey(s => s.RunId);
        model.Entity<Run>().HasMany(r => r.Memos).WithOne().HasForeignKey(m => m.RunId);
        model.Entity<Run>().HasIndex(r => new { r.YardId, r.DepartureUtc, r.Id });
        model.Entity<Stop>().HasIndex(s => new { s.RunId, s.Sequence }).IsUnique();
    }
}

public sealed class Run
{
    public long Id { get; set; }
    public long YardId { get; set; }
    public DateTime DepartureUtc { get; set; }
    public List<Stop> Stops { get; } = [];
    public List<Memo> Memos { get; } = [];
}

public sealed class Stop
{
    public long Id { get; set; }
    public long RunId { get; set; }
    public int Sequence { get; set; }
    public string Location { get; set; } = "";
}

public sealed class Memo
{
    public long Id { get; set; }
    public long RunId { get; set; }
    public string Content { get; set; } = "";
}
