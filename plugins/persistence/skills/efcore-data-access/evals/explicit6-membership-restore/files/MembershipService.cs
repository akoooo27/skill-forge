using Microsoft.EntityFrameworkCore;

namespace TrainingAccess;

public sealed class MembershipService(AccessDb db)
{
    public async Task<MembershipResult> ProvisionAsync(long personId, CancellationToken ct)
    {
        if (await db.Memberships.AnyAsync(m => m.PersonId == personId, ct))
            return MembershipResult.Active;

        db.Memberships.Add(new Membership
        {
            OrganizationId = db.OrganizationId, PersonId = personId, GrantedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
        return MembershipResult.Active;
    }

    public async Task<MembershipResult> RestoreAsync(long membershipId, CancellationToken ct)
    {
        var archived = await db.Memberships.IgnoreQueryFilters()
            .SingleOrDefaultAsync(m => m.Id == membershipId, ct);
        if (archived is null)
            return MembershipResult.Missing;
        if (archived.DeletedAt is null)
            return MembershipResult.Active;
        if (await db.Memberships.AnyAsync(m => m.PersonId == archived.PersonId, ct))
            return MembershipResult.Conflict;

        archived.DeletedAt = null;
        await db.SaveChangesAsync(ct);
        return MembershipResult.Active;
    }
}

public enum MembershipResult { Active, Missing, Conflict }

public sealed class AccessDb(DbContextOptions<AccessDb> options, RequestOrganization organization)
    : DbContext(options)
{
    public long OrganizationId { get; } = organization.Id;
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var membership = model.Entity<Membership>();
        membership.ToTable("memberships");
        membership.HasQueryFilter(m => m.OrganizationId == OrganizationId && m.DeletedAt == null);
        membership.HasIndex(m => new { m.OrganizationId, m.PersonId });
    }
}

public sealed record RequestOrganization(long Id);

public sealed class Membership
{
    public long Id { get; set; }
    public long OrganizationId { get; set; }
    public long PersonId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
