using Microsoft.EntityFrameworkCore;

public sealed class FormsDb(DbContextOptions<FormsDb> options) : DbContext(options)
{
    public DbSet<Form> Forms => Set<Form>();
    public DbSet<FormVersion> Versions => Set<FormVersion>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Form>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<FormVersion>().HasKey(x => new { x.TenantId, x.FormId, x.Id });
        model.Entity<Form>().HasOne<FormVersion>().WithMany()
            .HasForeignKey(x => new { x.TenantId, FormId = x.Id, Id = x.CurrentVersionId })
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class Form
{
    public Guid TenantId { get; set; }
    public Guid Id { get; set; }
    public Guid? CurrentVersionId { get; set; }
}

public sealed class FormVersion
{
    public Guid TenantId { get; set; }
    public Guid FormId { get; set; }
    public Guid Id { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
}
