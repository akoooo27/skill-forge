using Microsoft.EntityFrameworkCore;

sealed class DirectoryEntry {
    public long Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PartnerId { get; set; }
    public bool Listed { get; set; }
}
sealed class DirectoryDb(DbContextOptions<DirectoryDb> options) : DbContext(options) {
    public DbSet<DirectoryEntry> Entries => Set<DirectoryEntry>();
}
static class Startup {
    public static void Configure(DbContextOptionsBuilder options, string connectionString) =>
        options.UseSqlServer(connectionString);
}
static class DirectoryReads {
    public static Task<List<long>> Find(DirectoryDb db, Guid tenant, Guid[] partnerIds) {
        if (partnerIds.Length == 0) return Task.FromResult(new List<long>());
        return db.Entries.Where(e => e.TenantId == tenant && e.Listed && partnerIds.Contains(e.PartnerId))
            .OrderBy(e => e.Id).Select(e => e.Id).ToListAsync();
    }
}
