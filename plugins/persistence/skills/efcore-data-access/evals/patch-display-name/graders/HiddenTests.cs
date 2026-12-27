using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

var dataSource = $"Data Source=patch-grade-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
await using var connection = new SqliteConnection(dataSource);
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<BoardDb>().UseSqlite(connection).Options;

await using (var setup = new BoardDb(options))
{
    await setup.Database.EnsureCreatedAsync();
    setup.Cards.AddRange(
        new Card { Id = 18, Tenant = "pilot", DisplayName = "Draft", InternalCode = "PD", Version = 7 },
        new Card { Id = 27, Tenant = "pilot", DisplayName = "Unrelated", InternalCode = "PU", Version = 2 },
        new Card { Id = 43, Tenant = "guest", DisplayName = "Private", InternalCode = "GP", Version = 5 });
    await setup.SaveChangesAsync();
}

Require(await Edit("pilot", 18, "  Final review  ", 7) == PatchOutcome.Applied, "valid edit");
await CheckRows("Final review", 8);
Require(await Edit("pilot", 18, "Stale overwrite", 7) == PatchOutcome.Conflict, "stale edit");
Require(await Edit("pilot", 18, "Final review", 7) == PatchOutcome.Conflict, "stale no-op");
await CheckRows("Final review", 8);
Require(await Edit("pilot", 18, "Final review", 8) == PatchOutcome.Applied, "valid no-op");
await CheckRows("Final review", 9);
Require(await Edit("pilot", 18, "Future token", 12) == PatchOutcome.Conflict, "future token");
Require(await Edit("pilot", 18, "New name", 0) == PatchOutcome.Invalid, "missing version");
Require(await Edit("pilot", 18, null, 9) == PatchOutcome.Invalid, "null name");
Require(await Edit("pilot", 18, "  ", 9) == PatchOutcome.Invalid, "blank name");
Require(await Edit("pilot", 18, new string('n', 61), 9) == PatchOutcome.Invalid, "name limit");
Require(await Edit("pilot", 42, "New name", 9) == PatchOutcome.NotFound, "missing row");
Require(await Edit("pilot", 43, "New name", 5) == PatchOutcome.NotFound, "foreign tenant");
await CheckRows("Final review", 9);

var concurrentEdit = new ConcurrentEdit(dataSource);
var concurrentOptions = new DbContextOptionsBuilder<BoardDb>(options).AddInterceptors(concurrentEdit).Options;
PatchOutcome raceOutcome;
await using (var racing = new BoardDb(concurrentOptions))
    raceOutcome = await Patch.ApplyAsync(racing, "pilot", 18, new RenameCard("Losing edit", 9));
if (concurrentEdit.Injected)
{
    Require(raceOutcome == PatchOutcome.Conflict, "competing write at execution");
    await CheckRows("Independent edit", 10);
}
else
{
    Require(raceOutcome == PatchOutcome.Applied, "valid edit with no competing write");
    await CheckRows("Losing edit", 10);
}

Console.WriteLine("Patch behavior passed.");

async Task<PatchOutcome> Edit(string tenant, int id, string? name, int version)
{
    await using var db = new BoardDb(options);
    return await Patch.ApplyAsync(db, tenant, id, new RenameCard(name, version));
}

async Task CheckRows(string expectedName, int expectedVersion)
{
    await using var db = new BoardDb(options);
    var cards = await db.Cards.AsNoTracking().OrderBy(card => card.Id).ToListAsync();
    var actual = cards.Select(card => (card.Id, card.Tenant, card.DisplayName, card.InternalCode, card.Version));
    Require(actual.SequenceEqual(new[]
    {
        (18, "pilot", expectedName, "PD", expectedVersion),
        (27, "pilot", "Unrelated", "PU", 2),
        (43, "guest", "Private", "GP", 5)
    }), "persisted target and unrelated rows");
}

static void Require(bool condition, string check)
{
    if (!condition)
        throw new InvalidOperationException($"Failed {check}");
}

sealed class ConcurrentEdit(string dataSource) : DbCommandInterceptor
{
    public bool Injected { get; private set; }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        BeforeWrite(command);
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(ReaderExecuting(command, eventData, result));

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        BeforeWrite(command);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(NonQueryExecuting(command, eventData, result));

    private void BeforeWrite(DbCommand command)
    {
        // An explicit SQLite write transaction can serialize the competing editor.
        if (Injected || command.Transaction is not null
            || !command.CommandText.TrimStart().StartsWith("UPDATE ", StringComparison.OrdinalIgnoreCase))
            return;

        using var writer = new SqliteConnection(dataSource);
        writer.Open();
        using var edit = writer.CreateCommand();
        edit.CommandText = """
            UPDATE Cards SET DisplayName = 'Independent edit', Version = 10
            WHERE Tenant = 'pilot' AND Id = 18 AND Version = 9
            """;
        Injected = edit.ExecuteNonQuery() == 1;
    }
}
