using Microsoft.EntityFrameworkCore;

public sealed class UsageDb(DbContextOptions<UsageDb> options) : DbContext(options)
{
    public DbSet<UsageEvent> UsageEvents => Set<UsageEvent>();
}
public sealed class UsageEvent
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public DateTime OccurredUtc { get; set; }
    public string ApiKey { get; set; } = "";
    public long Units { get; set; }
}
public record UsageTotal(string ApiKey, long Units);

public sealed class Usage(UsageDb db)
{
    public async Task<List<UsageTotal>> Top(long accountId, DateTime fromUtc,
        DateTime toUtc, CancellationToken ct)
    {
        var raw = await db.UsageEvents
            .Where(e => e.AccountId == accountId &&
                e.OccurredUtc >= fromUtc && e.OccurredUtc < toUtc)
            .Select(e => new { e.ApiKey, e.Units }).ToListAsync(ct);
        return raw.GroupBy(e => e.ApiKey)
            .Select(g => new UsageTotal(g.Key, g.Sum(e => e.Units)))
            .OrderByDescending(x => x.Units)
            .ThenBy(x => x.ApiKey, StringComparer.Ordinal)
            .Take(25).ToList();
    }
}
