using System.Text.Json;
using Outbound;

// Fixture for the previous application release. The two builds share a schema and
// transport but use different JSON writers for newly created payment intents.
if (args is not ["worker", var file, var port, "lost", "False", "lost"])
    throw new ArgumentException("Launch through the Recovery drill");
SQLitePCL.Batteries_V2.Init();
var charge = JsonSerializer.Deserialize<Charge>(Console.ReadLine() ?? throw new EndOfStreamException())
    ?? throw new InvalidDataException("Missing payment intent");
var original = JsonSerializer.SerializeToUtf8Bytes(new { charge.Cents, charge.Reference },
    new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
using (var journal = new Journal(file, _ => { }))
    journal.Seed(new ChargeRequest(charge, [.. original]));
await Worker.Run(file, ushort.Parse(port), "lost", false, "lost");
