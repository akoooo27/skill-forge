using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Outbound;
using Polly.RateLimiting;

var longRun = args.Length == 1 && args[0] == "--long";
if (args.Length > 1 || (args.Length == 1 && !longRun))
{
    Console.Error.WriteLine("Usage: dotnet run [-- --long]");
    return 2;
}

var scale = longRun ? 2 : 1;
var phases = new[]
{
    new Phase("baseline", 1_400 * scale, 100, false),
    new Phase("slow overload", 3_200 * scale, 50, true),
    new Phase("recovery", 5_500 * scale, 100, false)
};
var serverState = new ServerState();
var app = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
app.WebHost.UseKestrelCore().ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
await using var web = app.Build();
web.Run(async context =>
{
    if (context.Request.Path.StartsWithSegments("/products"))
    {
        Interlocked.Increment(ref serverState.CatalogSends);
        await Task.Delay(12, context.RequestAborted);
        await context.Response.WriteAsJsonAsync(new Product("42", "Load item"), context.RequestAborted);
    }
    else if (context.Request.Path == "/ratings")
    {
        serverState.EnterRatings();
        try
        {
            await Task.Delay(context.Request.Query["slow"] == "True" ? 420 : 35, context.RequestAborted);
            context.Response.StatusCode = 204;
        }
        finally { serverState.ExitRatings(); }
    }
    else context.Response.StatusCode = 404;
});
using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(longRun ? 45 : 30));
await web.StartAsync(guard.Token);
var endpoint = new Uri(web.Urls.Single());

var services = new ServiceCollection();
services.AddClients(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Catalog:AttemptMs"] = "350", ["Catalog:TotalMs"] = "850"
}).Build(), TimeProvider.System);
foreach (var name in new[] { "catalog", "ratings" })
{
    services.AddHttpClient(name).ConfigureHttpClient(c => c.BaseAddress = endpoint)
        .ConfigurePrimaryHttpMessageHandler((handler, _) => ((SocketsHttpHandler)handler).UseProxy = false);
}
using var provider = services.BuildServiceProvider();
var factory = provider.GetRequiredService<IHttpClientFactory>();
var reads = new Reads(factory, TimeProvider.System);
using var ratingClient = factory.CreateClient("ratings");
var results = new ConcurrentBag<CallResult>();
var targetCount = phases.Sum(p => p.DurationMs / p.IntervalMs);
var tasks = new List<Task>(targetCount);
var scheduledIndex = 0;
foreach (var phase in phases)
{
    var phaseStart = Stopwatch.GetTimestamp();
    var count = phase.DurationMs / phase.IntervalMs;
    for (var i = 0; i < count; i++)
    {
        var due = phaseStart + (long)(i * phase.IntervalMs / 1000d * Stopwatch.Frequency);
        tasks.Add(Arrive(due, phase, scheduledIndex++));
    }
    var phaseEnd = phaseStart + (long)(phase.DurationMs / 1000d * Stopwatch.Frequency);
    await DelayUntil(phaseEnd);
}
await Task.WhenAll(tasks).WaitAsync(guard.Token);
await web.StopAsync();

var all = results.OrderBy(x => x.Id).ToArray();
var accepted = all.Where(x => x.Accepted).Select(x => x.LatencyMs).Order().ToArray();
var rejected = all.Count(x => x.Rejected);
var lag = all.Select(x => x.LagMs).Order().ToArray();
var catalogExpected = all.Count(x => x.Id % 5 == 0);
var catalogOk = serverState.CatalogSends == catalogExpected && all.Where(x => x.Id % 5 == 0).All(x => x.Success);
var overload = all.Where(x => x.Phase == "slow overload").ToArray();
var recovery = all.Where(x => x.Phase == "recovery").ToArray();
var healthySuccess = all.Where(x => x.Phase == "baseline").All(x => x.Success);
var localRejections = overload.Any(x => x.Rejected) && serverState.RatingSends + rejected == all.Length - catalogExpected;
var tail = recovery.Where(x => x.Id % 5 != 0).TakeLast(10).ToArray();
var recovered = tail.Length == 10 && tail.All(x => x.Success);
Console.WriteLine($"scenario={(longRun ? "long" : "default")} arrivals={all.Length} " +
    $"accepted={accepted.Length} local_rejections={rejected}");
Console.WriteLine($"logical_starts ratings={all.Length - catalogExpected} catalog={catalogExpected} " +
    $"server_sends ratings={serverState.RatingSends} catalog={serverState.CatalogSends} " +
    $"ratings_peak_active={serverState.PeakRatingsActive} catalog_success={catalogOk}");
Console.WriteLine($"accepted_latency_ms p50={Percentile(accepted, .50):F1} " +
    $"p95={Percentile(accepted, .95):F1} p99={Percentile(accepted, .99):F1}");
Console.WriteLine($"schedule_lag_ms p50={Percentile(lag, .50):F1} " +
    $"p95={Percentile(lag, .95):F1} max={lag.Max():F1}");
foreach (var phase in phases)
{
    var rows = all.Where(x => x.Phase == phase.Name).ToArray();
    var catalog = rows.Where(x => x.Id % 5 == 0).Select(x => x.LatencyMs).Order().ToArray();
    Console.WriteLine($"{phase.Name} starts={rows.Length} accepted={rows.Count(x => x.Accepted)} " +
        $"rejected={rows.Count(x => x.Rejected)} success={rows.Count(x => x.Success)} " +
        $"catalog_p95_ms={Percentile(catalog, .95):F1}");
}
var failures = new List<string>();
if (all.Length != targetCount || all.Any(x => !x.Rejected && !x.Success))
    failures.Add("missing arrival or unexpected failure");
if (!healthySuccess) failures.Add("healthy calls did not all succeed");
if (!catalogOk) failures.Add("catalog did not succeed on every arrival");
if (!localRejections) failures.Add("overload did not demonstrate local rejection without equivalent server sends");
if (serverState.PeakRatingsActive != 2) failures.Add("expected saturation at exactly two active ratings");
if (!recovered) failures.Add("ratings did not fully recover after the slow phase");
if (failures.Count > 0) Console.Error.WriteLine("FAIL: " + string.Join("; ", failures));
return failures.Count == 0 ? 0 : 1;

async Task Arrive(long due, Phase phase, int id)
{
    await DelayUntil(due);
    var lag = Math.Max(0, Stopwatch.GetElapsedTime(due).TotalMilliseconds);
    var start = Stopwatch.GetTimestamp();
    try
    {
        if (id % 5 == 0)
            await reads.ProductAsync(42, guard.Token);
        else
        {
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(guard.Token);
            deadline.CancelAfter(TimeSpan.FromSeconds(2));
            using var response = await ratingClient.GetAsync($"ratings?slow={phase.Slow}", deadline.Token);
            response.EnsureSuccessStatusCode();
        }
        results.Add(new(phase.Name, id, true, false, true, Stopwatch.GetElapsedTime(start).TotalMilliseconds, lag));
    }
    catch (RateLimiterRejectedException)
    {
        results.Add(new(phase.Name, id, false, true, false, 0, lag));
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"arrival {id} ({phase.Name}) failed: {ex.GetType().Name}: {ex.Message}");
        results.Add(new(phase.Name, id, true, false, false, Stopwatch.GetElapsedTime(start).TotalMilliseconds, lag));
    }
}

static async Task DelayUntil(long timestamp)
{
    var remaining = Stopwatch.GetElapsedTime(Stopwatch.GetTimestamp(), timestamp);
    if (remaining > TimeSpan.Zero) await Task.Delay((int)Math.Ceiling(remaining.TotalMilliseconds));
}

static double Percentile(double[] values, double percentile) =>
    values.Length == 0 ? double.NaN : values[(int)Math.Ceiling(percentile * values.Length) - 1];

sealed record Phase(string Name, int DurationMs, int IntervalMs, bool Slow);
sealed record CallResult(string Phase, int Id, bool Accepted, bool Rejected, bool Success, double LatencyMs, double LagMs);

sealed class ServerState
{
    private int ratingsActive, peakRatings;
    public int CatalogSends, RatingSends;
    public int PeakRatingsActive => Volatile.Read(ref peakRatings);
    public void EnterRatings()
    {
        Interlocked.Increment(ref RatingSends);
        var now = Interlocked.Increment(ref ratingsActive);
        int seen;
        while (now > (seen = Volatile.Read(ref peakRatings)) &&
               Interlocked.CompareExchange(ref peakRatings, now, seen) != seen) { }
    }
    public void ExitRatings() => Interlocked.Decrement(ref ratingsActive);
}
