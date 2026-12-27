using System.Data;
using Microsoft.EntityFrameworkCore;

sealed class Account {
    public int Id { get; set; }
    public List<Invoice> Invoices { get; set; } = [];
    public List<Credit> Credits { get; set; } = [];
}
sealed class Invoice {
    public long Id { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
}
sealed class Credit {
    public long Id { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
}
sealed class BillingDb(DbContextOptions<BillingDb> options) : DbContext(options) {
    public DbSet<Account> Accounts => Set<Account>();
}
sealed record AccountRow(int Id, decimal Invoiced, decimal Credited);
static class Export {
    public static Task<List<AccountRow>> Read(BillingDb db, int after, int limit) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(async () => {
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Snapshot);
            var accounts = await db.Accounts.AsNoTracking()
                .Where(a => a.Id > after).OrderBy(a => a.Id).Take(limit)
                .Include(a => a.Invoices).Include(a => a.Credits)
                .AsSplitQuery().ToListAsync();
            var rows = accounts.Select(a => new AccountRow(a.Id,
                a.Invoices.Sum(i => i.Amount), a.Credits.Sum(c => c.Amount))).ToList();
            await tx.CommitAsync();
            return rows;
        });
}
