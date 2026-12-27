using Microsoft.EntityFrameworkCore;

namespace VendorOps;

public sealed class VendorAudit
{
    public long Id { get; set; }
    public int VendorId { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public int Outcome { get; set; }
    public string RawPayload { get; set; } = "";
}

public sealed class VendorOpsDb(DbContextOptions<VendorOpsDb> options) : DbContext(options)
{
    public DbSet<VendorAudit> VendorAudits => Set<VendorAudit>();
}

public sealed record DigestItem(long Id, DateTimeOffset RecordedAt, string Rank);

public sealed class DigestReader(VendorOpsDb db)
{
    public Task<List<DigestItem>> ReadAsync(
        int vendorId, DateTimeOffset cutoff, CancellationToken ct) =>
        db.VendorAudits
            .AsNoTracking()
            .Where(x => x.VendorId == vendorId && x.RecordedAt >= cutoff)
            .OrderByDescending(x => x.RecordedAt)
            .ThenByDescending(x => x.Id)
            .Take(120)
            .Select(x => new DigestItem(x.Id, x.RecordedAt, Rank(x.Outcome)))
            .ToListAsync(ct);

    private static string Rank(int outcome) => outcome switch
    {
        0 => "ok",
        4 => "needs attention",
        _ => "review"
    };
}
