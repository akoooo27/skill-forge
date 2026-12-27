using Microsoft.EntityFrameworkCore;

public sealed class WorkOrderDb(DbContextOptions<WorkOrderDb> options) : DbContext(options)
{
    public DbSet<WorkOrder> Orders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<WorkOrder>().HasKey(w => new { w.TenantId, w.Id });
        model.Entity<WorkOrder>().HasMany(w => w.Tasks).WithOne()
            .HasForeignKey(t => new { t.TenantId, Id = t.WorkOrderId });
        model.Entity<WorkOrder>().HasMany(w => w.Materials).WithOne()
            .HasForeignKey(m => new { m.TenantId, Id = m.WorkOrderId });
    }
}

public sealed class WorkOrder
{
    public Guid TenantId { get; set; }
    public long Id { get; set; }
    public DateTimeOffset LastTouched { get; set; }
    public string Status { get; set; } = "";
    public List<WorkTask> Tasks { get; set; } = [];
    public List<Material> Materials { get; set; } = [];
}

public sealed record WorkTask(long Id, Guid TenantId, long WorkOrderId, string Instruction);
public sealed record Material(long Id, Guid TenantId, long WorkOrderId, string PartNo);
