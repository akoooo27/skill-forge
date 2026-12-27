using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<BoardDb>().UseSqlite(connection).Options;

await using (var setup = new BoardDb(options))
{
    await setup.Database.EnsureCreatedAsync();
    setup.Cards.Add(new Card { Id = 1, Tenant = "studio", DisplayName = "Draft", Version = 4 });
    await setup.SaveChangesAsync();
}

await using (var first = new BoardDb(options))
    Console.WriteLine(await Patch.ApplyAsync(first, "studio", 1, new("Review", 4)));
await using (var stale = new BoardDb(options))
    Console.WriteLine(await Patch.ApplyAsync(stale, "studio", 1, new("Publish", 4)));
