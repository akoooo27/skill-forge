using System.Data;
using Microsoft.EntityFrameworkCore;

public sealed class ExportDb(DbContextOptions<ExportDb> options) : DbContext(options)
{
    public DbSet<Statement> Statements => Set<Statement>();
}
public sealed class Statement
{
    public long Id { get; set; }
    public long TenantId { get; set; }
    public DateTime CreatedUtc { get; set; }
    public List<Charge> Charges { get; set; } = [];
    public List<Credit> Credits { get; set; } = [];
}
public sealed class Charge
{
    public long Id { get; set; }
    public long StatementId { get; set; }
}
public sealed class Credit
{
    public long Id { get; set; }
    public long StatementId { get; set; }
}

public sealed class Export(ExportDb db)
{
    public async Task<List<Statement>> ReadPage(long tenantId, int offset, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Snapshot, ct);
        var page = await db.Statements.AsNoTracking()
            .Where(s => s.TenantId == tenantId)
            .OrderBy(s => s.CreatedUtc).ThenBy(s => s.Id)
            .Skip(offset).Take(250)
            .Include(s => s.Charges).Include(s => s.Credits)
            .AsSplitQuery().ToListAsync(ct);
        await tx.CommitAsync(ct);
        return page;
    }
}
