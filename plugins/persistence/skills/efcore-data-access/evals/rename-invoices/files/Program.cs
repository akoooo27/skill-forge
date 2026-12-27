using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<InvoiceDb>().UseSqlite(connection).Options;
await using var db = new InvoiceDb(options);
await db.Database.MigrateAsync(InitialInvoices.Id);
await db.Database.ExecuteSqlRawAsync(
    "INSERT INTO Invoices (Id, CustomerId, ExternalNumber, TotalCents) VALUES (17, 4, 'APR-0017', 2895)");
await db.Database.MigrateAsync();

var invoice = await db.Invoices.SingleAsync();
Console.WriteLine($"Invoice {invoice.Id} has reference '{invoice.InvoiceNumber}'. Expected 'APR-0017'.");
