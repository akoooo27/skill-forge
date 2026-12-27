using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WorkPermits;

public sealed class LegacyDb(DbContextOptions<LegacyDb> options) : DbContext(options)
{
    public DbSet<Permit32> Permits => Set<Permit32>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Permit32>().ToTable("Permits");
        model.Entity<Permit32>().HasKey(p => p.Id);
        model.Entity<Permit32>().Property(p => p.Id).UseIdentityColumn();
        model.Entity<Attachment32>().ToTable("PermitAttachments");
        model.Entity<Attachment32>().HasKey(a => a.AttachmentId);
        model.Entity<Attachment32>().HasOne<Permit32>().WithMany().HasForeignKey(a => a.PermitId);
    }
}

public sealed class CandidateDb(DbContextOptions<CandidateDb> options) : DbContext(options)
{
    public DbSet<Permit64> Permits => Set<Permit64>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Permit64>().ToTable("Permits");
        model.Entity<Permit64>().HasKey(p => p.Id);
        model.Entity<Permit64>().Property(p => p.Id).UseIdentityColumn();
        model.Entity<Attachment64>().ToTable("PermitAttachments");
        model.Entity<Attachment64>().HasKey(a => a.AttachmentId);
        model.Entity<Attachment64>().HasOne<Permit64>().WithMany().HasForeignKey(a => a.PermitId);
    }
}

public sealed class LegacyList(LegacyDb db)
{
    public Task<int[]> RecentIds(int customerId, CancellationToken stop) =>
        db.Permits.Where(p => p.CustomerId == customerId)
          .OrderByDescending(p => p.Id).Select(p => p.Id).Take(100).ToArrayAsync(stop);
}

public sealed class Permit32 { public int Id { get; set; } public int CustomerId { get; set; } }
public sealed class Permit64 { public long Id { get; set; } public int CustomerId { get; set; } }
public sealed class Attachment32 { public long AttachmentId { get; set; } public int PermitId { get; set; } }
public sealed class Attachment64 { public long AttachmentId { get; set; } public long PermitId { get; set; } }
