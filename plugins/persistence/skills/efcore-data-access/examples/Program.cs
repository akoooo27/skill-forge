using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

if (args is not ["sqlite"] && args is not ["postgres", _])
    throw new ArgumentException("Use run.sh [sqlite|postgres]");
Lab.Port = args.Length == 2 ? int.Parse(args[1]) : null;
Console.WriteLine($"Provider {args[0]} | EF {typeof(DbContext).Assembly.GetName().Version}");
using (var db = new Store())
{
    db.Database.EnsureCreated();
    db.Database.OpenConnection();
    Console.WriteLine($"Engine {db.Database.GetDbConnection().ServerVersion}");
}
Scenarios.Reservations();
Scenarios.Settlement();
Scenarios.Orders();
Scenarios.Report();
Scenarios.Evolution();
Scenarios.Legacy();
Console.WriteLine($"PASS {args[0]}");

static class Lab
{
    internal static int? Port;
    internal static readonly string Run = "lab_" + Guid.NewGuid().ToString("N");
    internal static readonly List<string> Commands = [];
    public static void Configure(DbContextOptionsBuilder options, string suffix)
    {
        string name = Run + suffix;
        if (Port is int port)
            options.UseNpgsql(new Npgsql.NpgsqlConnectionStringBuilder
            {
                Host = "127.0.0.1", Port = port, Database = name, Username = "postgres",
                Password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
            }.ConnectionString);
        else options.UseSqlite($"Data Source={name}.db;Pooling=False");
        options.LogTo(Commands.Add, [RelationalEventId.CommandExecuted]);
    }

    public static void Check(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
        Console.WriteLine("OK " + message);
    }

    public static void Show(string label, string contains)
    {
        var command = Commands.Last(c => c.Contains(contains, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine($"{label}\n{command[command.IndexOf('\n')..].Trim()}");
    }
}

partial class Store : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder options) => Lab.Configure(options, "_store");
    protected override void OnModelCreating(ModelBuilder model)
    {
        ConfigureWrites(model);
        ConfigureQueries(model);
    }
    partial void ConfigureWrites(ModelBuilder model);
    partial void ConfigureQueries(ModelBuilder model);
}
