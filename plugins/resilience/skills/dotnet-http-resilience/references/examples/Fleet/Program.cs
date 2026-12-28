using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

SQLitePCL.Batteries_V2.Init();
if (args.Length > 0 && args[0] == "worker")
{
    if (args.Length != 7) throw new ArgumentException($"Invalid worker arguments: {args.Length}");
    await Worker.Run(args[1], args[2], args[3], args[4], args[5], int.Parse(args[6]));
    return;
}
if (args.Length != 0) throw new ArgumentException($"Unexpected arguments: {string.Join(' ', args)}");

await using var run = await Drill.Create();
await run.RunScenario("per-process", shared: false);
await run.RunScenario("atomic-shared", shared: true);
await run.RunUnavailable();
Console.WriteLine("Each GET returned 503; observations count actual server receives.");

sealed class Drill : IAsyncDisposable
{
    private const int FleetSize = 4;
    private readonly WebApplication server;
    private readonly ConcurrentDictionary<string, Barrier> barriers = new();
    private int sends;
    private readonly string directory;
    private readonly string database;
    private Uri Endpoint => new(server.Urls.Single());
    private readonly string assembly = Assembly.GetExecutingAssembly().Location;

    private Drill(WebApplication server, string directory, string database)
        => (this.server, this.directory, this.database) = (server, directory, database);

    public static async Task<Drill> Create()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"fleet-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var database = Path.Combine(directory, "budget.db");
        using (var db = Open(database, create: true))
        using (var cmd = db.CreateCommand())
        {
            cmd.CommandText = "CREATE TABLE budget(window TEXT PRIMARY KEY, used INTEGER NOT NULL CHECK(used BETWEEN 0 AND 2))";
            cmd.ExecuteNonQuery();
        }

        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
        var app = builder.Build();
        var drill = new Drill(app, directory, database);
        app.MapGet("/read", () =>
        {
            Interlocked.Increment(ref drill.sends);
            return Results.StatusCode(503);
        });
        app.MapPost("/barrier/{name}/{parties:int}", async (string name, int parties, HttpContext context) =>
        {
            var barrier = drill.barriers.GetOrAdd(name, _ => new Barrier(parties));
            if (!await barrier.Arrive(context.RequestAborted)) return Results.StatusCode(408);
            return Results.Ok();
        });
        using var startup = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await app.StartAsync(startup.Token);
        return drill;
    }

    public async Task RunScenario(string label, bool shared)
    {
        var window = Guid.NewGuid().ToString("N"); // Coordinator gives this immutable identity to every process in the window.
        sends = 0;
        await Fleet(window, shared, "scale", FleetSize);
        var scaled = sends;
        await Fleet(window, shared, "replacement", 1); // New process, same coordinator window.
        var replaced = sends - scaled;
        await Fleet(window, shared, "restart", 1); // Another process incarnation, still same window.
        var restarted = sends - scaled - replaced;
        var used = ReadUsed(database, window);
        await Fleet(Guid.NewGuid().ToString("N"), shared, "refill", 1); // Next controlled window.
        var refilled = sends - scaled - replaced - restarted;
        var expected = shared ? (10, 2, 2, 4, 2) : (12, 3, 3, 3, 0);
        if ((scaled, replaced, restarted, refilled, used) != expected)
            throw new InvalidOperationException($"{label}: observed ({scaled},{replaced},{restarted},{refilled},{used}) expected {expected}");
        Console.WriteLine($"{label}: scale-out receives={scaled}; replacement={replaced}; restart={restarted}; next-window={refilled}; shared-window extra claims={used}");
    }

    public async Task RunUnavailable()
    {
        sends = 0;
        var absent = Path.Combine(directory, "missing", "ledger.db");
        await Fleet(Guid.NewGuid().ToString("N"), shared: true, "unavailable", 1, absent);
        if (sends != 2) throw new InvalidOperationException("Unavailable budget must still allow the initial reads only");
        Console.WriteLine("budget-unavailable: initial receives=2; extra retries=0 (failed closed)");
    }

    private async Task Fleet(string window, bool shared, string phase, int count, string? ledger = null)
    {
        var name = $"{phase}-{Guid.NewGuid():N}";
        var children = new List<(Process Process, Task<string> Error)>();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        try
        {
            for (int i = 0; i < count; i++)
                children.Add(StartWorker(window, shared ? "shared" : "local", name, count, ledger ?? database));
            foreach (var child in children)
            {
                await child.Process.WaitForExitAsync(timeout.Token);
                if (child.Process.ExitCode != 0) throw new InvalidOperationException($"Worker failed: {await child.Error}");
            }
        }
        finally
        {
            foreach (var child in children)
            {
                if (!child.Process.HasExited) child.Process.Kill(entireProcessTree: true);
                await child.Process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(5));
                child.Process.Dispose();
            }
        }
    }

    private (Process Process, Task<string> Error) StartWorker(string window, string mode, string barrier, int count, string ledger)
    {
        var process = new Process { StartInfo = new ProcessStartInfo("dotnet") };
        process.StartInfo.ArgumentList.Add(assembly);
        foreach (var arg in new[] { "worker", Endpoint.ToString(), ledger, window, mode, barrier, count.ToString() }) process.StartInfo.ArgumentList.Add(arg);
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.UseShellExecute = false;
        process.Start();
        return (process, process.StandardError.ReadToEndAsync());
    }

    private static long ReadUsed(string file, string window)
    {
        using var db = Open(file, create: false);
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT used FROM budget WHERE window=$window";
        cmd.Parameters.AddWithValue("$window", window);
        return (long?)cmd.ExecuteScalar() ?? 0;
    }

    internal static SqliteConnection Open(string file, bool create)
    {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = file, Mode = create ? SqliteOpenMode.ReadWriteCreate : SqliteOpenMode.ReadWrite,
            Pooling = false, DefaultTimeout = 1
        }.ToString());
        db.Open();
        return db;
    }

    public async ValueTask DisposeAsync()
    {
        try { await server.StopAsync().WaitAsync(TimeSpan.FromSeconds(5)); }
        finally { await server.DisposeAsync(); Directory.Delete(directory, recursive: true); }
    }
}

sealed class Barrier(int parties)
{
    private int arrived;
    private readonly TaskCompletionSource open = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public async Task<bool> Arrive(CancellationToken cancellationToken)
    {
        if (Interlocked.Increment(ref arrived) == parties) open.TrySetResult();
        try { await open.Task.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken); return true; }
        catch (TimeoutException) { return false; }
    }
}

static class Worker
{
    public static async Task Run(string uri, string ledger, string window, string mode, string barrier, int parties)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        using var client = new HttpClient(new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false })
            { BaseAddress = new Uri(uri), Timeout = TimeSpan.FromSeconds(6) };
        int localRemaining = 1; // Two reads in this process share one extra attempt per window.
        for (var i = 0; i < 2; i++)
        {
            using var first = await client.GetAsync("read", timeout.Token);
            if (first.StatusCode != HttpStatusCode.ServiceUnavailable) throw new InvalidOperationException("Expected controlled 503");
            using var arrived = await client.PostAsync($"barrier/{barrier}-{i}/{parties}", null, timeout.Token);
            arrived.EnsureSuccessStatusCode();

            if (mode == "local")
            {
                if (localRemaining == 0) continue;
                localRemaining--;
            }
            else if (!TryClaim(ledger, window)) continue;
            using var retry = await client.GetAsync("read", timeout.Token);
            if (retry.StatusCode != HttpStatusCode.ServiceUnavailable) throw new InvalidOperationException("Expected controlled retry 503");
        }
    }

    private static bool TryClaim(string file, string window)
    {
        try
        {
            using var db = Drill.Open(file, create: false);
            using var cmd = db.CreateCommand();
            cmd.CommandText = "INSERT INTO budget(window, used) VALUES($window, 1) ON CONFLICT(window) DO UPDATE SET used=used+1 WHERE used<2 RETURNING used";
            cmd.Parameters.AddWithValue("$window", window);
            return cmd.ExecuteScalar() is not null;
        }
        catch (SqliteException) { return false; }
        catch (IOException) { return false; }
    }
}
