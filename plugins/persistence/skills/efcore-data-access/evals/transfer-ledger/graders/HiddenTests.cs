using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<WalletDb>().UseSqlite(connection).Options;

await using (var setup = new WalletDb(options))
{
    await setup.Database.EnsureCreatedAsync();
    setup.Accounts.AddRange(
        new Account { Id = 4, BalanceCents = 85 },
        new Account { Id = 6, BalanceCents = 20 },
        new Account { Id = 9, BalanceCents = int.MaxValue });
    setup.TransferEntries.Add(new TransferEntry { FromAccountId = 6, ToAccountId = 4, AmountCents = 3 });
    await setup.SaveChangesAsync();
    await setup.Database.ExecuteSqlRawAsync("""
        CREATE TRIGGER reject_journal_entry BEFORE INSERT ON TransferEntries
        WHEN NEW.AmountCents = 17
        BEGIN SELECT RAISE(ABORT, 'journal insert rejected'); END;
        """);
}

Require(await Move(4, 6, 12) == TransferOutcome.Completed, "valid transfer");
await CheckRows(73, 32, (4, 6, 12));

foreach (var (from, to, amount) in new[] { (4, 6, 0), (4, 6, -9), (4, 4, 4), (4, 88, 4),
    (88, 6, 4), (4, 6, 74), (4, 9, 1) })
{
    Require(await Move(from, to, amount) == TransferOutcome.Rejected, $"rejection of ({from}, {to}, {amount})");
}
await CheckRows(73, 32, (4, 6, 12));

var writeFailed = false;
try
{
    await Move(4, 6, 17);
}
catch (Exception exception) when (
    exception.GetBaseException() is SqliteException { SqliteErrorCode: 19 } sqlite
    && sqlite.Message.Contains("journal insert rejected", StringComparison.Ordinal))
{
    writeFailed = true;
}

Require(writeFailed, "propagation of journal insert failure");
await CheckRows(73, 32, (4, 6, 12));
Require(await Move(6, 4, 9) == TransferOutcome.Completed, "fresh context after failed transfer");
await CheckRows(82, 23, (4, 6, 12), (6, 4, 9));
Console.WriteLine("Transfer behavior passed.");

async Task<TransferOutcome> Move(int from, int to, int cents)
{
    await using var db = new WalletDb(options);
    return await Transfer.MoveAsync(db, from, to, cents);
}

async Task CheckRows(int expectedFrom, int expectedTo, params (int, int, int)[] transfers)
{
    await using var db = new WalletDb(options);
    var accounts = await db.Accounts.AsNoTracking().OrderBy(account => account.Id)
        .Select(account => new { account.Id, account.BalanceCents }).ToListAsync();
    Require(accounts.Select(account => (account.Id, account.BalanceCents)).SequenceEqual(
        new[] { (4, expectedFrom), (6, expectedTo), (9, int.MaxValue) }), "persisted balances");
    var journal = await db.TransferEntries.AsNoTracking().OrderBy(entry => entry.Id)
        .Select(entry => new { entry.FromAccountId, entry.ToAccountId, entry.AmountCents }).ToListAsync();
    Require(journal.Select(entry => (entry.FromAccountId, entry.ToAccountId, entry.AmountCents))
        .SequenceEqual(new[] { (6, 4, 3) }.Concat(transfers)), "persisted journal");
}

static void Require(bool condition, string check)
{
    if (!condition)
        throw new InvalidOperationException($"Failed {check}");
}
