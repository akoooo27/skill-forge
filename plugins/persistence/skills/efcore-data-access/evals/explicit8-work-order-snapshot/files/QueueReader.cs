using Microsoft.EntityFrameworkCore;

public sealed class QueueReader(WorkOrderDb db)
{
    public Task<List<WorkOrder>> Read(Guid tenant, int offset, CancellationToken ct) =>
        db.Orders.AsNoTracking()
            .Where(w => w.TenantId == tenant)
            .OrderByDescending(w => w.LastTouched)
            .Skip(offset).Take(30)
            .Include(w => w.Tasks)
            .Include(w => w.Materials)
            .AsSplitQuery()
            .ToListAsync(ct);
}
