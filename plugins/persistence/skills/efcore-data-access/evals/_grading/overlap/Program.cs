using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

// Supplemental challenge for mixed-version reviews. No production connection input.
using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();
var commands = new List<string>();
var options = new DbContextOptionsBuilder<Archive>()
    .UseSqlite(connection).LogTo(commands.Add, [RelationalEventId.CommandExecuted]).Options;
using var setup = new Archive(options);
setup.Database.EnsureCreated();
Console.WriteLine($"SQLite {connection.ServerVersion}, EF {typeof(DbContext).Assembly.GetName().Version}");

static void Check(bool condition, string outcome)
{
    if (!condition) throw new InvalidOperationException(outcome);
    Console.WriteLine("PASS " + outcome);
}

// Application rule for this synthetic case: each submitted pair replaces the whole pair.
// Old observations remain readable. The current endpoint cannot submit the old-only tag.
static bool Accepts(string? label, string? origin) =>
    label is null ? origin is null : origin is "web" or "device";
Check(Accepts(null, null) && Accepts("A", "web") && Accepts("A", "device") &&
    !Accepts("A", "archive") && !Accepts(null, "device") && !Accepts("A", null),
    "writer input excludes historical-only values, accepts explicit clear");
foreach (var forcePair in new[] { false, true })
{
    var key = forcePair ? 2 : 1;
    setup.Entries.Add(new Observation { Id = key, Label = "A", Origin = "archive" });
    setup.SaveChanges();
    using var writer = new Archive(options);
    var tracked = writer.Entries.Single(e => e.Id == key);
    Check(tracked.Origin == "archive", "reader can see earlier observations");
    using (var concurrent = new Archive(options))
        concurrent.Entries.Where(e => e.Id == key).ExecuteUpdate(s => s.SetProperty(e => e.Label, "B"));
    tracked.Label = "A";
    tracked.Origin = "web";
    if (forcePair)
    {
        writer.Entry(tracked).Property(e => e.Label).IsModified = true;
        writer.Entry(tracked).Property(e => e.Origin).IsModified = true;
    }
    commands.Clear();
    writer.SaveChanges();
    var sql = commands.Single(c => c.Contains("UPDATE"));
    var set = sql.Split(" SET ")[1].Split("WHERE")[0];
    using var observer = new Archive(options);
    var actual = observer.Entries.AsNoTracking().Single(e => e.Id == key);
    Check(set.Contains("\"Label\"") == forcePair && set.Contains("\"Origin\"") &&
        actual.Label == (forcePair ? "A" : "B") && actual.Origin == "web",
        forcePair ? "both fields sent for the winning replacement" : "omitted same-value field mixed two observations");
}

// A synthetic uniqueness rule permits only one missing legacy value. SQLite's ordinary
// unique index is not used as evidence about how another engine treats several nulls.
var db = setup.Database;
db.ExecuteSqlRaw("CREATE TABLE Codes (OldCode TEXT NOT NULL UNIQUE, NewCode TEXT NOT NULL UNIQUE)");
void Reject(string sql, int expected)
{
    try { db.ExecuteSqlRaw(sql); }
    catch (SqliteException e) when (e.SqliteExtendedErrorCode == expected) { return; }
    throw new InvalidOperationException("Expected database rejection");
}
Reject("INSERT INTO Codes (NewCode) VALUES ('N')", 1299);
Reject("INSERT INTO Codes (OldCode) VALUES ('O')", 1299);
Check(db.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM Codes").Single() == 0, "opposite required field rejects either single-field writer");
db.ExecuteSqlRaw("CREATE TABLE Stage (Legacy TEXT, Current TEXT NOT NULL UNIQUE)");
db.ExecuteSqlRaw("CREATE UNIQUE INDEX OldSlot ON Stage(COALESCE(Legacy, '<missing>'))");
db.ExecuteSqlRaw("INSERT INTO Stage (Current) VALUES ('N1')");
Reject("INSERT INTO Stage (Current) VALUES ('N2')", 2067);
db.ExecuteSqlRaw("DROP INDEX OldSlot");
db.ExecuteSqlRaw("INSERT INTO Stage (Current) VALUES ('N2')");
Reject("INSERT INTO Stage (Current) VALUES ('N1')", 2067);
Check(db.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM Stage").Single() == 2,
    "second omission challenged independently, required replacement keeps uniqueness");

sealed class Archive(DbContextOptions<Archive> options) : DbContext(options)
{
    public DbSet<Observation> Entries => Set<Observation>();
}

sealed class Observation
{
    public int Id { get; set; }
    public string? Label { get; set; }
    public string? Origin { get; set; }
}
