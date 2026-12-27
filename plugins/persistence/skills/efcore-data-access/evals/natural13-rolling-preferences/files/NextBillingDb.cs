using Microsoft.EntityFrameworkCore;

namespace Billing.Next;

public sealed class Account
{
    public long Id { get; set; }
    public bool PaymentHold { get; set; }
}

public sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
}

public sealed class CollectionsScanner(BillingDb db)
{
    public Task<List<long>> GetEligibleAccounts(CancellationToken cancellationToken) =>
        db.Accounts.Where(a => !a.PaymentHold).Select(a => a.Id).ToListAsync(cancellationToken);
}
