using Microsoft.EntityFrameworkCore;

sealed class Job {
    public long Id { get; set; }
    public Guid TenantId { get; set; }
    public short LaneId { get; set; }
    public int State { get; set; }
    public DateTimeOffset ReadyAt { get; set; }
    public string Details { get; set; } = "";
}
sealed class JobsDb(DbContextOptions<JobsDb> options) : DbContext(options) {
    public DbSet<Job> Jobs => Set<Job>();
    protected override void OnModelCreating(ModelBuilder b) {
        b.Entity<Job>().ToTable("jobs");
        b.Entity<Job>().HasIndex(x => new { x.TenantId, x.LaneId, x.ReadyAt })
            .IsDescending(false, false, true).HasDatabaseName("ix_jobs_lane_ready");
    }
}
static class Dashboard {
    public static Task<List<long>> Load(JobsDb db, Guid tenant, short lane, int take) =>
        db.Jobs.Where(x => x.TenantId == tenant && x.LaneId == lane && x.State == 2)
            .OrderByDescending(x => x.ReadyAt).ThenByDescending(x => x.Id)
            .Select(x => x.Id).Take(take).ToListAsync();
}
