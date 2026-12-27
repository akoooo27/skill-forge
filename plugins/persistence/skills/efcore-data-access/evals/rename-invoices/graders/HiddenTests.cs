using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<InvoiceDb>().UseSqlite(connection).Options;

async Task Migrate(string? target = null)
{
    await using var db = new InvoiceDb(options);
    await db.Database.MigrateAsync(target);
}

async Task Execute(string sql)
{
    await using var command = connection.CreateCommand();
    command.CommandText = sql;
    await command.ExecuteNonQueryAsync();
}

static void Expect<T>(IEnumerable<T> actual, IEnumerable<T> expected, string check)
{
    if (!actual.SequenceEqual(expected))
        throw new InvalidOperationException($"Failed {check}. Expected [{string.Join(", ", expected)}], got [{string.Join(", ", actual)}].");
}

async Task CheckSchema(string numberColumn, string phase)
{
    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT name, type, [notnull], pk FROM pragma_table_info('Invoices') ORDER BY name";
    var columns = new List<(string Name, string Type, long Required, long PrimaryKey)>();
    await using (var reader = await command.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
            columns.Add((reader.GetString(0), reader.GetString(1), reader.GetInt64(2), reader.GetInt64(3)));
    }

    Expect(columns, new[]
    {
        ("CustomerId", "INTEGER", 1L, 0L),
        ("Id", "INTEGER", 1L, 1L),
        (numberColumn, "TEXT", 1L, 0L),
        ("TotalCents", "INTEGER", 1L, 0L)
    }.OrderBy(column => column.Item1, StringComparer.Ordinal), $"{phase} schema");

    command.CommandText = "SELECT name FROM pragma_index_info('IX_Invoices_Lookup') ORDER BY seqno";
    var indexColumns = new List<string>();
    await using (var reader = await command.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
            indexColumns.Add(reader.GetString(0));
    }

    Expect(indexColumns, new[] { "CustomerId", numberColumn }, $"{phase} lookup index");

    command.CommandText = "SELECT [unique], partial FROM pragma_index_list('Invoices') WHERE name = 'IX_Invoices_Lookup'";
    var indexAttributes = new List<(long Unique, long Partial)>();
    await using (var reader = await command.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
            indexAttributes.Add((reader.GetInt64(0), reader.GetInt64(1)));
    }

    Expect(indexAttributes, new[] { (0L, 0L) }, $"{phase} lookup index attributes");
}

async Task CheckUpgradedRows(IEnumerable<(int, int, string, int)> expected, string check)
{
    await using var db = new InvoiceDb(options);
    var invoices = await db.Invoices.AsNoTracking().OrderBy(row => row.Id).ToListAsync();
    Expect(invoices.Select(row => (row.Id, row.CustomerId, row.InvoiceNumber, row.TotalCents)), expected, check);
}

async Task CheckHistory(params string[] expected)
{
    await using var db = new InvoiceDb(options);
    Expect(await db.Database.GetAppliedMigrationsAsync(), expected, "migration history");
}

const string initial = "20261201000000_InitialInvoices";
const string latest = "20261202000000_RenameInvoiceNumber";
await Migrate(initial);
await Execute("""
    INSERT INTO Invoices (Id, CustomerId, ExternalNumber, TotalCents)
    VALUES (17, 4, 'APR-0017', 2895), (42, 4, '  INV-0042  ', 14400), (109, 7, 'APR-0017', 399)
    """);

(int, int, string, int)[] original = [(17, 4, "APR-0017", 2895), (42, 4, "  INV-0042  ", 14400), (109, 7, "APR-0017", 399)];
await Migrate();
await CheckUpgradedRows(original, "upgraded rows");
await CheckSchema("InvoiceNumber", "upgraded");
await CheckHistory(initial, latest);

await Migrate();
await CheckUpgradedRows(original, "repeated upgrade rows");
await CheckHistory(initial, latest);

await using (var db = new InvoiceDb(options))
{
    var edited = await db.Invoices.SingleAsync(row => row.Id == 42);
    edited.InvoiceNumber = "INV-'42'-B";
    db.Invoices.Add(new Invoice { Id = 227, CustomerId = 8, InvoiceNumber = "無-0227", TotalCents = 63500 });
    await db.SaveChangesAsync();
}

(int, int, string, int)[] afterWrites = [(17, 4, "APR-0017", 2895), (42, 4, "INV-'42'-B", 14400), (109, 7, "APR-0017", 399), (227, 8, "無-0227", 63500)];
await Migrate(initial);
await CheckSchema("ExternalNumber", "downgraded");
await CheckHistory(initial);

await using (var command = connection.CreateCommand())
{
    command.CommandText = "SELECT Id, CustomerId, ExternalNumber, TotalCents FROM Invoices ORDER BY Id";
    await using var reader = await command.ExecuteReaderAsync();
    var rows = new List<(int, int, string, int)>();
    while (await reader.ReadAsync())
        rows.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetInt32(3)));
    Expect(rows, afterWrites, "downgraded rows");
}

await Migrate();
await CheckUpgradedRows(afterWrites, "re-upgraded rows");
await CheckSchema("InvoiceNumber", "re-upgraded");
await CheckHistory(initial, latest);
