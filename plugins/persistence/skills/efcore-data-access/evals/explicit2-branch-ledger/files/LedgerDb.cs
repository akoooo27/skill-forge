using Microsoft.EntityFrameworkCore;

sealed class Branch {
    public long Id { get; set; }
    public int OrgId { get; set; }
    public string BranchCode { get; set; } = "";
    public bool Retired { get; set; }
    public List<LedgerEntry> Entries { get; set; } = [];
}
sealed class LedgerEntry {
    public long Id { get; set; }
    public int OrgId { get; set; }
    public string? BranchCode { get; set; }
    public decimal Amount { get; set; }
    public Branch? Branch { get; set; }
}
sealed class LedgerDb(DbContextOptions<LedgerDb> options) : DbContext(options) {
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder b) {
        b.Entity<Branch>().HasKey(x => x.Id);
        b.Entity<Branch>().HasAlternateKey(x => x.BranchCode);
        b.Entity<Branch>().HasQueryFilter(x => !x.Retired);
        b.Entity<LedgerEntry>().HasOne(x => x.Branch).WithMany(x => x.Entries)
            .HasPrincipalKey(x => x.BranchCode).HasForeignKey(x => x.BranchCode);
    }
}

static class Detail {
    public static Task<LedgerEntry?> Load(LedgerDb db, int organization, long entryId) =>
        db.LedgerEntries.Where(e => e.Id == entryId && e.OrgId == organization)
            .Include(e => e.Branch).SingleOrDefaultAsync();
}

static class BranchPicker {
    public static Task<List<Branch>> Load(LedgerDb db, int organization) =>
        db.Branches.Where(x => x.OrgId == organization)
            .OrderBy(x => x.BranchCode).ToListAsync();
}
