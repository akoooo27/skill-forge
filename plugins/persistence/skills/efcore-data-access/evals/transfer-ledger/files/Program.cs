using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<WalletDb>().UseSqlite(connection).Options;

await using (var setup = new WalletDb(options))
{
    await setup.Database.EnsureCreatedAsync();
    setup.Accounts.AddRange(new Account { Id = 1, BalanceCents = 50 }, new Account { Id = 2 });
    await setup.SaveChangesAsync();
    await setup.Database.ExecuteSqlRawAsync("""
        CREATE TRIGGER journal_closed BEFORE INSERT ON TransferEntries
        BEGIN SELECT RAISE(ABORT, 'journal closed'); END;
        """);
}

try
{
    await using var db = new WalletDb(options);
    await Transfer.MoveAsync(db, 1, 2, 10);
}
catch (DbUpdateException exception)
{
    Console.WriteLine(exception.GetBaseException().Message);
}

await using var read = new WalletDb(options);
Console.WriteLine($"Source balance: {await read.Accounts.Where(x => x.Id == 1).Select(x => x.BalanceCents).SingleAsync()}");
