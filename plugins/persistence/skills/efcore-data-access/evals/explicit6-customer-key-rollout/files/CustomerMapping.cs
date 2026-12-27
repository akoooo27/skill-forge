using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PartnerDirectory;

public sealed class LegacyCustomer
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public string ExternalKey { get; set; } = "";
}

public sealed class CandidateCustomer
{
    public long Id { get; set; }
    public long AccountId { get; set; }
    public string CustomerKey { get; set; } = "";
}

public sealed class LegacyCustomerMapping : IEntityTypeConfiguration<LegacyCustomer>
{
    public void Configure(EntityTypeBuilder<LegacyCustomer> entity)
    {
        entity.ToTable("Customers", "directory");
        entity.Property(c => c.ExternalKey).HasMaxLength(64).IsRequired();
        entity.HasIndex(c => new { c.AccountId, c.ExternalKey })
            .IsUnique().HasDatabaseName("UX_Customers_Account_Key");
    }
}

public sealed class CandidateCustomerMapping : IEntityTypeConfiguration<CandidateCustomer>
{
    public void Configure(EntityTypeBuilder<CandidateCustomer> entity)
    {
        entity.ToTable("Customers", "directory");
        entity.Property(c => c.CustomerKey).HasMaxLength(64).IsRequired();
        entity.HasIndex(c => new { c.AccountId, c.CustomerKey })
            .IsUnique().HasDatabaseName("UX_Customers_Account_Key");
    }
}
