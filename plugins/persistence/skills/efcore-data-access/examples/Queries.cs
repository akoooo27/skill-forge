using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Data.Common;
using System.Globalization;

// SQL shape experiments: one context model, tenant filter and provider-visible execution.
partial class Store
{
    public int QueryTenantId { get; set; } = 701;
    public DbSet<QueryCustomer> QueryCustomers => Set<QueryCustomer>();
    public DbSet<QueryOrder> QueryOrders => Set<QueryOrder>();
    public DbSet<QueryLine> QueryLines => Set<QueryLine>();
    public DbSet<QueryPayment> QueryPayments => Set<QueryPayment>();
    public DbSet<QueryShipment> QueryShipments => Set<QueryShipment>();
    public DbSet<QueryReportRow> QueryReportRows => Set<QueryReportRow>();

    partial void ConfigureQueries(ModelBuilder model)
    {
        model.Entity<QueryCustomer>().ToTable("query_customers");
        model.Entity<QueryCustomer>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<QueryOrder>().ToTable("query_orders");
        model.Entity<QueryOrder>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<QueryOrder>().HasQueryFilter(x => x.TenantId == QueryTenantId);
        model.Entity<QueryOrder>().HasOne(x => x.Customer).WithMany()
            .HasForeignKey(x => new { x.TenantId, x.CustomerId });
        model.Entity<QueryOrder>().HasIndex(x => new { x.TenantId, x.PlacedAt, x.Id });
        model.Entity<QueryLine>().ToTable("query_lines");
        model.Entity<QueryLine>().HasKey(x => new { x.TenantId, x.OrderId, x.Number });
        model.Entity<QueryLine>().HasOne<QueryOrder>().WithMany(x => x.Lines)
            .HasForeignKey(x => new { x.TenantId, x.OrderId });
        model.Entity<QueryPayment>().ToTable("query_payments");
        model.Entity<QueryPayment>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<QueryPayment>().HasOne<QueryOrder>().WithMany(x => x.Payments)
            .HasForeignKey(x => new { x.TenantId, x.OrderId });
        model.Entity<QueryShipment>().ToTable("query_shipments");
        model.Entity<QueryShipment>().HasKey(x => new { x.TenantId, x.Id });
        model.Entity<QueryShipment>().HasOne<QueryOrder>().WithMany(x => x.Shipments)
            .HasForeignKey(x => new { x.TenantId, x.OrderId });
        model.Entity<QueryReportRow>().ToTable("query_report");
        model.Entity<QueryReportRow>().HasKey(x => x.Id);
        model.Entity<QueryReportRow>().Property(x => x.Id).ValueGeneratedNever();
    }
}

class QueryCustomer
{
    public int TenantId { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
class QueryOrder
{
    public int TenantId { get; set; }
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public QueryCustomer Customer { get; set; } = null!;
    public List<QueryLine> Lines { get; set; } = [];
    public List<QueryPayment> Payments { get; set; } = [];
    public List<QueryShipment> Shipments { get; set; } = [];
}
class QueryLine
{
    public int TenantId { get; set; }
    public int OrderId { get; set; }
    public int Number { get; set; }
    public long AmountCents { get; set; }
}
class QueryPayment
{
    public int TenantId { get; set; }
    public int Id { get; set; }
    public int OrderId { get; set; }
    public long AmountCents { get; set; }
}
class QueryShipment
{
    public int TenantId { get; set; }
    public int Id { get; set; }
    public int OrderId { get; set; }
    public DateTime RecordedAt { get; set; }
    public string Status { get; set; } = "";
}
class QueryReportRow
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int State { get; set; }
    public int Sequence { get; set; }
    public long AmountCents { get; set; }
    public string Payload { get; set; } = "";
}
record QueryReportCard(int Id, int Sequence, long AmountCents);

static partial class Scenarios
{
    public static void Orders()
    {
        using var seed = new Store();
        var instant = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);
        foreach (int tenant in new[] { 701, 702 })
        {
            seed.QueryCustomers.Add(new() { TenantId = tenant, Id = 1, Name = $"Customer {tenant}" });
            for (int id = 1; id <= 6; id++)
            {
                var order = new QueryOrder
                {
                    TenantId = tenant, Id = id, CustomerId = 1,
                    PlacedAt = instant.AddDays(id <= 4 ? 0 : -1),
                    Lines = [new() { TenantId = tenant, OrderId = id, Number = 1, AmountCents = id * 100 },
                             new() { TenantId = tenant, OrderId = id, Number = 2, AmountCents = 50 }],
                    Payments = [new() { TenantId = tenant, Id = id, OrderId = id, AmountCents = id * 100 }],
                    Shipments = [new() { TenantId = tenant, Id = id * 2, OrderId = id,
                                        RecordedAt = instant, Status = "Packed" },
                                 new() { TenantId = tenant, Id = id * 2 + 1, OrderId = id,
                                        RecordedAt = instant, Status = "Dispatched" }]
                };
                seed.QueryOrders.Add(order);
            }
        }
        seed.SaveChanges();
        using var db = new Store(); // A fresh context keeps the command-count demonstration honest.
        Lab.Check(db.QueryOrders.Count() == 6, "tenant filter exposes six orders");
        Lab.Check(db.QueryOrders.IgnoreQueryFilters().Count() == 12,
            "broken scope bypasses filter and exposes both tenants");
        Lab.Check(db.QueryOrders.All(x => x.Customer.Name == "Customer 701"),
            "composite tenant relationship selects the correct customer");

        int start = Lab.Commands.Count;
        var roots = db.QueryOrders.AsNoTracking().OrderBy(x => x.Id).ToList();
        var slowTotals = roots.Select(order => db.QueryLines
            .Where(line => line.TenantId == db.QueryTenantId && line.OrderId == order.Id)
            .Sum(line => line.AmountCents)).ToArray();
        int nPlusOne = Lab.Commands.Count - start;
        Lab.Check(nPlusOne == roots.Count + 1, "explicit N+1 uses seven commands for six orders");

        var cards = db.QueryOrders.AsNoTracking().Select(x => new
        {
            x.Id, x.PlacedAt, Customer = x.Customer.Name, LineCount = x.Lines.Count,
            TotalCents = x.Lines.Sum(l => l.AmountCents),
            PaidCents = x.Payments.Sum(p => (long?)p.AmountCents) ?? 0L,
            Shipment = x.Shipments.OrderByDescending(s => s.RecordedAt).ThenByDescending(s => s.Id)
                .Select(s => s.Status).FirstOrDefault()
        });
        start = Lab.Commands.Count;
        var projected = cards.OrderBy(x => x.Id).ToList();
        int projectedCommands = Lab.Commands.Count - start;
        Lab.Check(projectedCommands == 1 && projected.Select(x => x.TotalCents).SequenceEqual(slowTotals),
            "one projection command returns the same totals as N+1");
        Lab.Check(projected.All(x => x.LineCount == 2 && x.TotalCents == x.PaidCents + 50
            && x.Shipment == "Dispatched" && x.Customer == "Customer 701"),
            "projection preserves lines, payments, customer and deterministic latest shipment");
        Console.WriteLine($"Orders commands: N+1={nPlusOne}; projection={projectedCommands}");
        Lab.Show("Orders projection SQL", "query_orders");

        var first = cards.OrderByDescending(x => x.PlacedAt).ThenByDescending(x => x.Id).Take(2).ToList();
        var cursor = first[^1];
        var dateOnly = cards.Where(x => x.PlacedAt < cursor.PlacedAt)
            .OrderByDescending(x => x.PlacedAt).ThenByDescending(x => x.Id).Take(2).ToList();
        Lab.Check(dateOnly[0].Id == 6, "broken date-only cursor skips equal-date orders 2 and 1");
        var seen = new List<int>(first.Select(x => x.Id));
        while (true)
        {
            // Leading date bound retains a range predicate; the exact condition excludes prior ties.
            var next = cards.Where(x => x.PlacedAt <= cursor.PlacedAt
                    && (x.PlacedAt < cursor.PlacedAt || x.Id < cursor.Id))
                .OrderByDescending(x => x.PlacedAt).ThenByDescending(x => x.Id).Take(2).ToList();
            if (next.Count == 0) break;
            seen.AddRange(next.Select(x => x.Id));
            cursor = next[^1];
        }
        Lab.Check(seen.SequenceEqual(new[] { 4, 3, 2, 1, 6, 5 }) && seen.Distinct().Count() == 6,
            "compound seek cursor visits every tied row exactly once in deterministic order");
        Lab.Show("Compound seek SQL (inspect access and residual predicates in target plan)", "query_orders");
    }

    public static void Report()
    {
        using var db = new Store();
        // Rare tenant plus rare state, wide unused payload, and a bounded sequence range.
        db.QueryReportRows.AddRange(Enumerable.Range(1, 24000).Select(i => new QueryReportRow
        {
            Id = i, TenantId = i % 10 == 1 ? 701 : 700,
            State = i % 100 < 20 ? 1 : 0, Sequence = i,
            AmountCents = 100 + i % 997, Payload = new string('x', 180)
        }));
        db.SaveChanges();
        db.ChangeTracker.Clear();
        var query = db.QueryReportRows.AsNoTracking()
            .Where(x => x.TenantId == 701 && x.State == 1 && x.Sequence >= 18000)
            .OrderBy(x => x.Sequence).ThenBy(x => x.Id)
            .Select(x => new QueryReportCard(x.Id, x.Sequence, x.AmountCents));
        bool postgres = db.Database.IsNpgsql();
        Console.WriteLine($"Report experiment: {(postgres ? "PostgreSQL" : "SQLite")}; 24,000 rows; rare tenant/state");
        db.Database.ExecuteSqlRaw("ANALYZE query_report");
        var expected = query.ToList();
        Lab.Check(expected.Count == 120, "report expected bounded rare-tenant result contains 120 rows");
        Lab.Show("Report actual executed SQL", "query_report");
        string sql = query.ToQueryString();
        ShowQueryPlan(db, "BEFORE composite index", sql);
        var before = MeasureReport(query, expected);
        // Intentionally an experiment-created index: there is no pre-existing equivalent model index.
        db.Database.ExecuteSqlRaw("CREATE INDEX ix_query_report_tenant_state_sequence_id ON query_report (\"TenantId\", \"State\", \"Sequence\", \"Id\")");
        db.Database.ExecuteSqlRaw("ANALYZE query_report");
        ShowQueryPlan(db, "AFTER composite index", sql);
        var after = MeasureReport(query, expected);
        Console.WriteLine($"Report milliseconds (same rows, five measured runs; no speed assertion): before=[{string.Join(", ", before.Select(x => x.ToString("F3", CultureInfo.InvariantCulture)))}]; after=[{string.Join(", ", after.Select(x => x.ToString("F3", CultureInfo.InvariantCulture)))}]");
        Console.WriteLine("Interpret the provider's scan/seek, residual filters, row estimates and sort nodes. Compare result identity first; timings include warm caches and are illustrative, not a provider ranking.");
    }

    static double[] MeasureReport(IQueryable<QueryReportCard> query, List<QueryReportCard> expected)
    {
        _ = query.ToList(); // Warm-up is excluded from measured repetitions on each side.
        var values = new double[5];
        for (int i = 0; i < values.Length; i++)
        {
            var timer = Stopwatch.StartNew();
            var actual = query.ToList();
            timer.Stop();
            Lab.Check(actual.SequenceEqual(expected), $"report repetition {i + 1} preserves ordered results");
            values[i] = timer.Elapsed.TotalMilliseconds;
        }
        return values;
    }

    static void ShowQueryPlan(Store db, string label, string sql)
    {
        // The query uses constants, so ToQueryString is executable SQL for both providers here.
        db.Database.OpenConnection();
        using DbCommand command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = (db.Database.IsNpgsql() ? "EXPLAIN " : "EXPLAIN QUERY PLAN ") + sql;
        using DbDataReader reader = command.ExecuteReader();
        Console.WriteLine(label);
        while (reader.Read())
            Console.WriteLine(string.Join(" | ", Enumerable.Range(0, reader.FieldCount).Select(reader.GetValue)));
        db.Database.CloseConnection();
    }
}
