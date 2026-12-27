using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

// A controlled schedule on one SQLite connection. Each attempt and read gets its own context.
// Only the task's terminal statuses are modeled here. Publication is a row, never a network call.
using var db = new SqliteConnection("Data Source=:memory:");
db.Open();
var options = new DbContextOptionsBuilder<Dispatch>().UseSqlite(db).Options;
using (var seed = new Dispatch(options))
{
    seed.Database.EnsureCreated();
    seed.Moves.AddRange(Enumerable.Range(1, 7).Select(i => new Move { Id = i, Account = i == 4 ? 20 : 19 }));
    seed.SaveChanges();
}
Console.WriteLine($"SQLite {db.ServerVersion}, EF {typeof(DbContext).Assembly.GetName().Version}");

string? Lookup(string id, int account, int transfer)
{
    using var reader = new Dispatch(options);
    var found = reader.Bindings.AsNoTracking().SingleOrDefault(x => x.Id == id);
    if (found is null) return null;
    return found.Account == account && found.Transfer == transfer ? found.Result : "invalid";
}

string Submit(string id, int account, int transfer, bool rememberLoser = true,
              Action? afterMiss = null, bool stopBeforeCommit = false)
{
    var result = Lookup(id, account, transfer);
    if (result is not null) return result;
    afterMiss?.Invoke();
    try
    {
        using var writer = new Dispatch(options);
        using var tx = writer.Database.BeginTransaction();
        var row = writer.Moves.Where(m => m.Id == transfer && m.Account == account);
        if (!row.Any()) throw new InvalidOperationException("Missing target");
        int changed = row.Where(m => m.Held)
            .ExecuteUpdate(s => s.SetProperty(m => m.Held, false).SetProperty(m => m.Winner, id));
        var outcome = changed == 1 ? "released" : "already processed";
        if (changed == 1 || rememberLoser)
            writer.Bindings.Add(new Binding { Id = id, Account = account, Transfer = transfer, Result = outcome });
        writer.SaveChanges(); // A collision must undo this attempt's earlier update.
        if (changed == 1)
            writer.Notices.Add(new Notice { Id = id, Account = account, Transfer = transfer });
        writer.SaveChanges();
        if (stopBeforeCommit) return "aborted";
        tx.Commit();
        return outcome;
    }
    catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 or 2067 })
    {
        var winner = Lookup(id, account, transfer);
        if (winner is null) throw;
        return winner;
    }
}

void Check(bool ok, string label)
{
    if (!ok) throw new InvalidOperationException(label);
    Console.WriteLine("PASS " + label);
}

foreach (var (id, account, transfer) in new[] { ("missing", 19, 100), ("outside", 20, 1) })
{
    try
    {
        Submit(id, account, transfer);
        throw new InvalidOperationException("Out-of-scope target was accepted");
    }
    catch (InvalidOperationException error) when (error.Message == "Missing target")
    {
        Check(Lookup(id, account, transfer) is null, $"no terminal receipt for {id} target");
    }
}

Check(Submit("A", 19, 1) == "released" && Submit("A", 19, 1) == "released", "successful replay");
Check(Submit("unbound", 19, 1, false) == "already processed" &&
      Submit("unbound", 19, 2, false) == "released", "negative control reproduced losing ID reuse");
Check(Submit("B", 19, 1) == "already processed" && Submit("B", 19, 1) == "already processed" &&
      Submit("B", 19, 3) == "invalid" && Submit("B", 20, 4) == "invalid",
      "losing ID bound without permission to release another target");
Check(Submit("race", 19, 3, afterMiss: () => Check(Submit("race", 20, 4) == "released",
      "different-pair winner")) == "invalid", "different-pair loser rolled back");
Check(Submit("same", 19, 5, afterMiss: () => Check(Submit("same", 19, 5) == "released",
      "same-pair winner")) == "released", "loser returned original success");
Check(Submit("stop", 19, 6, stopBeforeCommit: true) == "aborted", "forced interruption");
Check(Submit("late", 19, 7, afterMiss: () => Check(Submit("first", 19, 7) == "released",
      "distinct ID winner")) == "already processed", "distinct ID bound after losing transition");
using var observer = new Dispatch(options);
var moves = observer.Moves.AsNoTracking().OrderBy(m => m.Id).ToArray();
var notices = observer.Notices.AsNoTracking().ToArray();
Check(moves.Select(m => m.Winner).SequenceEqual(new string?[] { "A", "unbound", null, "race", "same", null, "first" })
    && moves.All(m => m.Held == (m.Winner is null)) && notices.Length == 5
    && moves.Where(m => !m.Held).All(m => notices.Count(n =>
        n.Id == m.Winner && n.Transfer == m.Id && n.Account == m.Account) == 1)
    && !observer.Bindings.Any(b => b.Id == "stop")
    && observer.Bindings.Count(b => b.Result == "already processed") == 2,
    "fresh read confirmed all targets and bindings, no effect for losers or interruption");

sealed class Dispatch(DbContextOptions<Dispatch> options) : DbContext(options)
{
    public DbSet<Move> Moves => Set<Move>();
    public DbSet<Binding> Bindings => Set<Binding>();
    public DbSet<Notice> Notices => Set<Notice>();
}

sealed class Move
{
    public int Id { get; set; }
    public int Account { get; set; }
    public bool Held { get; set; } = true;
    public string? Winner { get; set; }
}

sealed class Binding
{
    public required string Id { get; set; }
    public int Account { get; set; }
    public int Transfer { get; set; }
    public required string Result { get; set; }
}

sealed class Notice
{
    public required string Id { get; set; }
    public int Account { get; set; }
    public int Transfer { get; set; }
}
