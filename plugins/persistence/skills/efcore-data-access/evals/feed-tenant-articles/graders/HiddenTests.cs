using System.Data.Common;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<NewsDb>().UseSqlite(connection).Options;

await using (var setup = new NewsDb(options))
{
    await setup.Database.EnsureCreatedAsync();
    setup.Authors.AddRange(
        new Author { Tenant = "east", Id = 1, Name = "Rowan" },
        new Author { Tenant = "east", Id = 2, Name = "Nia" },
        new Author { Tenant = "west", Id = 1, Name = "Wren" },
        new Author { Tenant = "west", Id = 2, Name = "Vega" },
        new Author { Tenant = "west", Id = 7, Name = "Private" });
    setup.Articles.AddRange(
        Article("east", 19, 7, "Wind", 100),
        Article("east", 20, 1, "Cedar", 100),
        Article("east", 21, 2, "Overlook", 100),
        Article("east", 22, 1, "Shoal", 99),
        Article("east", 24, 1, "Draft", 102, published: false),
        Article("west", 20, 2, "Bay", 115),
        Article("west", 21, 7, "Wharf", 120));
    setup.Comments.AddRange(
        Comment("east", 1, 21, true),
        Comment("east", 2, 21, true),
        Comment("east", 3, 21, false),
        Comment("east", 4, 20, false),
        Comment("east", 5, 22, true),
        Comment("west", 1, 21, true),
        Comment("west", 2, 20, true));
    for (var id = 100; id < 400; id++)
    {
        setup.Articles.Add(Article("east", id, 1, $"Article {id}", 190 - id));
        setup.Articles.Add(Article("west", id, 2, $"Other {id}", 190 - id, published: false));
        setup.Comments.Add(Comment("east", id, id, true));
        setup.Comments.Add(Comment("west", id, id, true));
    }

    await setup.SaveChangesAsync();
}

var original = await Snapshot();
var top = new FeedRow[]
{
    new(21, "Overlook", "Nia", 2),
    new(20, "Cedar", "Rowan", 0),
    new(19, "Wind", null, 0),
    new(22, "Shoal", "Rowan", 1)
};

await CheckPage("east", 0, 2, top[..2]);
await CheckPage("east", 2, 2, top[2..]);
await CheckPage("east", 0, 8, [
    ..top, new(100, "Article 100", "Rowan", 1), new(101, "Article 101", "Rowan", 1),
    new(102, "Article 102", "Rowan", 1), new(103, "Article 103", "Rowan", 1)]);
await CheckPage("west", 0, 20, [new(21, "Wharf", "Private", 1), new(20, "Bay", "Vega", 1)]);
await CheckPage("east", 1000, 2, []);
await CheckPage("north", 0, 2, []);
await CheckInput(-1, 5);
await CheckInput(0, 0);
await CheckInput(0, 21);
Require(await Snapshot() == original, "feed leaves persisted data unchanged");
Console.WriteLine("Feed behavior passed.");

async Task CheckPage(string tenant, int offset, int limit, FeedRow[] expected)
{
    var reads = new ReadStats();
    var commands = 0;
    var measured = new DbContextOptionsBuilder<NewsDb>(options)
        .AddInterceptors(reads)
        .LogTo(_ => commands++, [RelationalEventId.CommandExecuted])
        .Options;

    await using var db = new NewsDb(measured);
    var actual = await Feed.ReadAsync(db, tenant, offset, limit);
    Require(actual.SequenceEqual(expected), $"feed rows for {tenant}, offset {offset}, limit {limit}");
    Require(commands <= 3 && (expected.Length == 0 || commands > 0), $"command budget, observed {commands}");
    Require(reads.Rows <= 7 * limit + 3, $"bounded page reads, observed {reads.Rows}");
    Require(!db.ChangeTracker.Entries().Any(), "no tracked entities");
}

async Task CheckInput(int offset, int limit)
{
    var commands = 0;
    var measured = new DbContextOptionsBuilder<NewsDb>(options)
        .LogTo(_ => commands++, [RelationalEventId.CommandExecuted])
        .Options;

    await using var db = new NewsDb(measured);
    try
    {
        await Feed.ReadAsync(db, "east", offset, limit);
    }
    catch (ArgumentOutOfRangeException)
    {
        Require(commands == 0, "invalid request issues no commands");
        return;
    }

    throw new InvalidOperationException("Failed invalid paging input");
}

async Task<string> Snapshot()
{
    await using var db = new NewsDb(options);
    return JsonSerializer.Serialize(new
    {
        Articles = await db.Articles.OrderBy(x => x.Tenant).ThenBy(x => x.Id).ToListAsync(),
        Authors = await db.Authors.OrderBy(x => x.Tenant).ThenBy(x => x.Id).ToListAsync(),
        Comments = await db.Comments.OrderBy(x => x.Tenant).ThenBy(x => x.Id).ToListAsync()
    });
}

static Article Article(string tenant, int id, int authorId, string title, int order, bool published = true) =>
    new()
    {
        Tenant = tenant, Id = id, AuthorId = authorId, Title = title,
        PublicationOrder = order, Published = published
    };

static Comment Comment(string tenant, int id, int articleId, bool visible) =>
    new() { Tenant = tenant, Id = id, ArticleId = articleId, Visible = visible };

static void Require(bool condition, string check)
{
    if (!condition)
        throw new InvalidOperationException($"Failed {check}");
}

sealed class ReadStats : DbCommandInterceptor
{
    public int Rows { get; private set; }

    public override InterceptionResult DataReaderDisposing(
        DbCommand command, DataReaderDisposingEventData eventData, InterceptionResult result)
    {
        Rows += eventData.ReadCount;
        return result;
    }
}
