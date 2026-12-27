using Microsoft.EntityFrameworkCore;

public sealed class PublishingDb(DbContextOptions<PublishingDb> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Audience> Audiences => Set<Audience>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Document>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<Audience>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<Document>().HasOne<Audience>().WithMany()
            .HasForeignKey(x => new { x.TenantId, Id = x.AudienceId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class Document
{
    public Guid TenantId { get; set; }
    public long Id { get; set; }
    public long? AudienceId { get; set; }
}

public sealed record Audience(Guid TenantId, long Id);
