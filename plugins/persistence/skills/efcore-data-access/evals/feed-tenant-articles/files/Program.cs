using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<NewsDb>().UseSqlite(connection).Options;

await using (var setup = new NewsDb(options))
{
    await setup.Database.EnsureCreatedAsync();
    setup.Authors.Add(new Author { Tenant = "east", Id = 1, Name = "Casey" });
    setup.Articles.Add(new Article { Tenant = "east", Id = 1, AuthorId = 1, Title = "Calendar", Published = true });
    setup.Comments.Add(new Comment { Tenant = "west", Id = 1, ArticleId = 1, Visible = true });
    await setup.SaveChangesAsync();
}

await using var db = new NewsDb(options);
foreach (var row in await Feed.ReadAsync(db, "east", 0, 5))
    Console.WriteLine(row);
