using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using var db = new Archive();
db.Database.OpenConnection();
db.Database.EnsureCreated();
Console.WriteLine($"EF {typeof(DbContext).Assembly.GetName().Version}, SQLite provider {typeof(SqliteDbContextOptionsBuilderExtensions).Assembly.GetName().Version}, engine {db.Database.GetDbConnection().ServerVersion}");
db.AddRange(new Ticket(1, 7, false), new Ticket(2, 7, true),
            new Ticket(3, 8, false), new Ticket(4, 8, true), new Ticket(5, 7, true, true));
db.SaveChanges();
var tickets = db.Set<Ticket>();
Verify(tickets, 1);
Verify(tickets.IgnoreQueryFilters(), 1, 2, 3, 4, 5); // The original bug
#if OLD
Verify(tickets.IgnoreQueryFilters().Where(t => t.Team == db.Team && !t.Restricted), 1, 2);
#else
Verify(tickets.IgnoreQueryFilters(["Closed"]), 1, 2);
#endif
Console.WriteLine("PASS archive");

static void Verify(IQueryable<Ticket> query, params int[] expected)
{
    var ids = query.OrderBy(t => t.Id).Select(t => t.Id).ToArray();
    if (!ids.SequenceEqual(expected)) throw new Exception($"Incorrect scope: {string.Join(',', ids)}");
}
record Ticket(int Id, int Team, bool Closed, bool Restricted = false);
class Archive : DbContext
{
    public int Team => 7;
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite("Data Source=:memory:").LogTo(Console.WriteLine, [RelationalEventId.CommandExecuted]);
    protected override void OnModelCreating(ModelBuilder model)
    {
#if OLD
        model.Entity<Ticket>().HasQueryFilter(t => t.Team == Team && !t.Closed && !t.Restricted);
#else
        model.Entity<Ticket>().HasQueryFilter("Team", t => t.Team == Team)
            .HasQueryFilter("Closed", t => !t.Closed)
            .HasQueryFilter("Restricted", t => !t.Restricted);
#endif
    }
}
