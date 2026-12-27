using Microsoft.EntityFrameworkCore;

namespace Royalties;

public sealed class RegisterDb(DbContextOptions<RegisterDb> options) : DbContext(options)
{
    public DbSet<RoyaltyEntry> Entries => Set<RoyaltyEntry>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<RoyaltyEntry>().ToTable("RoyaltyEntries");
        model.Entity<RoyaltyEntry>().HasKey(x => x.EntryId);
    }
}

public sealed class RoyaltyEntry
{
    public long EntryId { get; set; }
    public int AccountId { get; set; }
    public DateTime PostedUtc { get; set; }
    public decimal Gross { get; set; }
    public string Currency { get; set; } = "";
}

public sealed record Cursor(DateTime PostedUtc, long EntryId);
public sealed record RegisterRow(long EntryId, DateTime PostedUtc, decimal Gross, string Currency);

public sealed class Register(RegisterDb db)
{
    public Task<List<RegisterRow>> Page(int accountId, DateTime requestedMonthUtc,
        Cursor? after, CancellationToken stop)
    {
        var query = db.Entries.AsNoTracking().Where(e => e.AccountId == accountId &&
            EF.Functions.DateDiffMonth(requestedMonthUtc, e.PostedUtc) == 0);
        if (after is { } cursor)
        {
            var (time, id) = cursor;
            query = query.Where(e => e.PostedUtc < time || (e.PostedUtc == time && e.EntryId < id));
        }
        return query.OrderByDescending(e => e.PostedUtc).ThenByDescending(e => e.EntryId)
            .Select(e => new RegisterRow(e.EntryId, e.PostedUtc, e.Gross, e.Currency))
            .Take(100).ToListAsync(stop);
    }
}
