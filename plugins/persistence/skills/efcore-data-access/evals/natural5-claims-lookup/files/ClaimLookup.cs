using Microsoft.EntityFrameworkCore;

namespace Claims;

public sealed class ClaimsDb(DbContextOptions<ClaimsDb> options) : DbContext(options)
{
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Claim>().ToTable("Claim");
        modelBuilder.Entity<Claim>().HasIndex(x => new { x.FacilityId, x.ExternalId }).IsUnique();
        modelBuilder.Entity<Claim>().Property(x => x.ExternalId).HasMaxLength(40);
    }
}

public sealed class Claim
{
    public long Id { get; set; }
    public int FacilityId { get; set; }
    public string ExternalId { get; set; } = "";
    public string State { get; set; } = "";
}

public sealed record ClaimMatch(string ExternalId, string State);

public sealed class ClaimLookup
{
    public async Task<ClaimMatch[]> FindAsync(string customerConnection, int facility,
        IReadOnlyCollection<string> requestedIds, CancellationToken cancellationToken)
    {
        var ids = requestedIds.Distinct(StringComparer.Ordinal).ToArray();
        if (ids.Length == 0)
            return [];
        if (ids.Length > 80)
            throw new ArgumentOutOfRangeException(nameof(requestedIds));

        var options = new DbContextOptionsBuilder<ClaimsDb>().UseSqlServer(customerConnection).Options;
        await using var db = new ClaimsDb(options);
        return await db.Claims.AsNoTracking()
            .Where(x => x.FacilityId == facility && ids.Contains(x.ExternalId))
            .Select(x => new ClaimMatch(x.ExternalId, x.State))
            .ToArrayAsync(cancellationToken);
    }
}
