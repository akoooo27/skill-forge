using Microsoft.EntityFrameworkCore;

namespace Billing.Legacy;

public sealed class Account
{
    public long Id { get; set; }
    public bool SuppressCollections { get; set; }
}

public sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
}

public sealed class HoldWriter(BillingDb db)
{
    public async Task SetHold(long accountId, bool onHold, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.SingleAsync(a => a.Id == accountId, cancellationToken);
        account.SuppressCollections = onHold;
        await db.SaveChangesAsync(cancellationToken);
    }
}
