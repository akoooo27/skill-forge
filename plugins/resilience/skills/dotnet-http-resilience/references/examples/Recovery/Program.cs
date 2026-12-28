using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Outbound;

SQLitePCL.Batteries_V2.Init();
if (args is ["worker", var file, var port, var action, var expired, var checkpoint])
{
    await Worker.Run(file, ushort.Parse(port), action, bool.Parse(expired), checkpoint);
    return;
}
if (args.Length != 0) throw new ArgumentException("Run without arguments");

await Drill("claimed", keyed: false, expectedPosts: 0);
await Drill("committed", keyed: false, expectedPosts: 1);
await Drill("committed", keyed: true, expectedPosts: 1);
await Drill("lost", keyed: false, expectedPosts: 1);
await Drill("lost", keyed: true, expectedPosts: 2);
await Drill("lost", keyed: true, expectedPosts: 1, expired: true);
await Drill("saving", keyed: false, expectedPosts: 1);
await Drill("saved", keyed: true, expectedPosts: 1);
foreach (var status in new[] { 409, 202, 200, 503 }) await InconclusiveReply(status);
foreach (int status in new[] { 202, 206 }) await NonfinalReport(status);
foreach (var snapshot in Enum.GetValues<Snapshot>()) await Upgrade(snapshot);
await CrashAfterRecoveryPost();
await InterruptedLookup();
await RacingReconcilers(firstReportEmpty: true);
await RacingReconcilers(firstReportEmpty: false);

static async Task Drill(string stage, bool keyed, int expectedPosts, bool expired = false)
{
    await using var run = await CreateRun(keyed, stage == "committed" ? 1 : 0, expired: expired);
    await run.Launch(stage, crash: true);
    var audit = run.Journal;
    var provider = run.Provider;
    var saved = stage == "saved";
    var evidence = stage switch { "lost" => "ReplyLost", "saved" => "Final", _ => "InFlight" };
    if (audit.Evidence != evidence || audit.Claims != 1 || audit.State != (saved ? Outcome.Confirmed : Outcome.Unknown) ||
        audit.Confirmations != (saved ? 1 : 0))
        throw new InvalidOperationException("Unexpected persisted state at crash");

    await Task.WhenAll(run.Launch("contend"), run.Launch("contend"));
    if (audit.State != (saved || expectedPosts == 2 ? Outcome.Confirmed : Outcome.Unknown))
        throw new InvalidOperationException("Unexpected result before settlement lookup");
    await run.Launch("lookup");
    await run.Launch("redeliver");
    await run.Launch("recover");

    var expectedEffects = expectedPosts == 0 ? 0 : 1;
    if (provider.Invalid || provider.Posts != expectedPosts || provider.Effects.Count != expectedEffects ||
        provider.Lookups != (saved || expectedPosts == 2 ? 0 : 1) ||
        audit.Claims != Math.Max(1, expectedPosts) || audit.Confirmations != expectedEffects ||
        audit.State != (expectedEffects == 0 ? Outcome.Unknown : Outcome.Confirmed))
        throw new InvalidOperationException($"Unexpected recovery in {stage}, keyed={keyed}, expired={expired}");
    Console.WriteLine($"{stage} keyed={keyed} expired={expired} posts={provider.Posts} " +
        $"charges={provider.Effects.Count} confirmations={audit.Confirmations} state={audit.State}");
}

static async Task InconclusiveReply(int status)
{
    await using var run = await CreateRun(keyed: true, holdPost: 0, status: status);
    await run.Launch("inconclusive", crash: true);
    Assert(run.Journal.Evidence == "Inconclusive" && !run.Journal.LookupOnly,
        "reply evidence must survive the worker");
    await Task.WhenAll(run.Launch("contend"), run.Launch("contend"));
    await run.Launch("redeliver");
    await run.Launch("lookup");
    await run.Launch("recover");
    Assert(!run.Provider.Invalid && run.Provider.Posts == 1 && run.Provider.Lookups == 1 &&
        run.Journal.Claims == 1 && run.Journal.LookupOnly && run.Journal.State == Outcome.Unknown &&
        run.Journal.Confirmations == 0 && run.Provider.Effects.Count == 0,
        $"HTTP {status} cannot authorize replay or fulfillment");
    Console.WriteLine($"inconclusive status={status} keyed=true posts=1 lookups=1 state=Unknown");
}

static async Task NonfinalReport(int status)
{
    // No charge exists, but the provider echoes matching fields in a nonfinal report.
    await using var run = await CreateRun(keyed: true, holdPost: 0, status: 202, lookupStatus: status);
    await run.Launch("inconclusive", crash: true);
    await run.Launch("lookup");
    await run.Launch("recover");
    Assert(!run.Provider.Invalid && run.Provider.Posts == 1 && run.Provider.Effects.Count == 0 &&
        run.Provider.Lookups == 1 && run.Journal.LookupOnly && run.Journal.State == Outcome.Unknown &&
        run.Journal.Confirmations == 0, "Matching fields in a nonfinal report cannot establish settlement");
    Console.WriteLine($"lookup status={status} posts=1 charges=0 confirmations=0 state=Unknown");
}

static async Task Upgrade(Snapshot snapshot)
{
    await using var run = await CreateRun(keyed: true, holdPost: 0, previousWriter: true);
    await run.Launch("lost", crash: true); // V1 persisted the intent and sent the first request.
    Assert(run.Journal.Evidence == "ReplyLost" && run.Provider.FirstDiffersFromV2 &&
        run.Provider.Posts == 1 && run.Provider.Effects.Count == 1, "Expected a distinct v1 representation");

    if (snapshot != Snapshot.Intact) run.InjectSnapshotFault(snapshot);
    await run.Launch("recover"); // V2 must never regenerate the body with its current writer.
    var intact = snapshot == Snapshot.Intact;
    if (!intact)
    {
        Assert(run.Journal.LookupOnly && run.Journal.Claims == 1 && run.Journal.Confirmations == 0 &&
            run.Journal.State == Outcome.Unknown && run.Provider.Posts == 1, "Unsafe snapshot replay");
        await run.Launch("lookup");
    }
    await run.Launch("recover");
    Assert(!run.Provider.Invalid && run.Provider.Posts == (intact ? 2 : 1) &&
        run.Provider.Lookups == (intact ? 0 : 1) && run.Provider.Effects.Count == 1 &&
        run.Journal.State == Outcome.Confirmed && run.Journal.Confirmations == 1,
        "Upgrade must preserve the original payment or resolve it only by lookup");
    Console.WriteLine($"v1-to-v2 snapshot={snapshot} posts={run.Provider.Posts} " +
        $"lookups={run.Provider.Lookups} charges=1 confirmations=1");
}

static async Task CrashAfterRecoveryPost()
{
    await using var run = await CreateRun(keyed: true, holdPost: 2);
    await run.Launch("lost", crash: true);
    Assert(run.Journal.Claims == 1 && run.Journal.State == Outcome.Unknown && !run.Journal.LookupOnly,
        "first committed crash state");
    await run.Launch("recover", crash: true, checkpoint: "committed");
    Assert(run.Journal.Claims == 2 && run.Journal.State == Outcome.Unknown && !run.Journal.LookupOnly,
        "recovery POST crash state");
    Assert(!run.Provider.Invalid && run.Provider.Posts == 2 && run.Provider.Effects.Count == 1,
        "two identical keyed POSTs, one provider effect");
    await run.Launch("recover");
    Assert(run.Provider.Posts == 2 && run.Journal.State == Outcome.Unknown, "no third POST before lookup");
    await run.Launch("lookup");
    await run.Launch("recover");
    Assert(!run.Provider.Invalid && run.Journal.LookupOnly && run.Journal.Claims == 2 &&
        run.Journal.State == Outcome.Confirmed && run.Journal.Confirmations == 1 &&
        run.Provider.Posts == 2 && run.Provider.Effects.Count == 1 && run.Provider.Lookups == 1,
        "lookup confirms once and prevents third POST");
    Console.WriteLine("recovery-post-crash posts=2 charges=1 lookups=1 confirmations=1 state=Confirmed");
}

static async Task InterruptedLookup()
{
    await using var run = await CreateRun(keyed: true, holdPost: 0);
    await run.Launch("lost", crash: true);
    await run.Launch("lookup", crash: true, checkpoint: "lookup-marked");
    Assert(run.Journal.LookupOnly && run.Journal.State == Outcome.Unknown && run.Provider.Lookups == 0 &&
        run.Journal.Claims == 1,
        "lookup intent persisted before HTTP");
    await run.Launch("recover");
    Assert(run.Provider.Posts == 1 && run.Journal.Claims == 1, "no POST after lookup intent");
    await run.Launch("lookup", crash: true, checkpoint: "lookup-received");
    Assert(run.Journal.State == Outcome.Unknown && run.Journal.Confirmations == 0, "evidence lost before save");
    await run.Launch("recover");
    await run.Launch("lookup");
    Assert(!run.Provider.Invalid && run.Journal.LookupOnly && run.Journal.State == Outcome.Confirmed && run.Journal.Confirmations == 1 &&
        run.Provider.Posts == 1 && run.Provider.Lookups == 2, "lookup restart settles once");
    Console.WriteLine("interrupted-lookup persisted=true posts=1 lookups=2 confirmations=1 state=Confirmed");
}

static async Task RacingReconcilers(bool firstReportEmpty)
{
    await using var run = await CreateRun(keyed: true, holdPost: 0, firstReportEmpty: firstReportEmpty);
    await run.Launch("lost", crash: true);
    var readers = Task.WhenAll(run.Launch("lookup"), run.Launch("lookup"));
    try
    {
        await run.Provider.BothLookups.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert(run.Journal.LookupOnly && run.Journal.State == Outcome.Unknown, "racing lookups persist lookup-only");
        await run.Launch("recover"); // Must finish while both HTTP requests are still blocked.
        Assert(run.Provider.Posts == 1 && run.Journal.Claims == 1, "reconciler does not retain SQLite lock over HTTP");
    }
    finally
    {
        run.Provider.ReleaseLookups.TrySetResult();
        await readers;
    }
    Assert(!run.Provider.Invalid && run.Journal.LookupOnly && run.Journal.State == Outcome.Confirmed &&
        run.Journal.Confirmations == 1 && run.Provider.Posts == 1 && run.Provider.Lookups == 2 &&
        run.Provider.Effects.Count == 1, "racing lookups must produce one local confirmation");
    var reports = firstReportEmpty ? "inconclusive,positive" : "positive,positive";
    Console.WriteLine($"racing-reconcilers posts=1 lookups=2 reports={reports} confirmations=1 state=Confirmed");
}

static async Task<Run> CreateRun(bool keyed, int holdPost, bool? firstReportEmpty = null, bool expired = false,
    int status = 201, int lookupStatus = 200, bool previousWriter = false)
{
    var intent = new Charge(Guid.NewGuid(), 4200, keyed ? Guid.NewGuid().ToString("N") : null,
        DateTimeOffset.UtcNow.AddHours(23));
    var provider = new Provider(intent, holdPost, firstReportEmpty, status, lookupStatus);
    var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
    builder.WebHost.UseKestrelCore().ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
    var server = builder.Build();
    server.Run(provider.Handle);
    using var startup = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    await server.StartAsync(startup.Token);
    var port = new Uri(server.Urls.Single()).Port;
    var directory = Directory.CreateTempSubdirectory();
    var file = Path.Combine(directory.FullName, "journal.db");
    var journal = new Journal(file, _ => { }, create: true);
    if (!previousWriter) journal.Seed(ChargeRequest.Create(intent));
    int contenders = 0;
    var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    async Task Launch(string action, bool crash = false, string? checkpoint = null)
    {
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var v1 = previousWriter && action == "lost";
        var worker = v1 ? Path.Combine(AppContext.BaseDirectory, "RecoveryV1.dll") : typeof(Worker).Assembly.Location;
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, UseShellExecute = false,
            ArgumentList = { worker, "worker", file, port.ToString(), action,
                (!crash && expired).ToString(), checkpoint ?? action }
        };
        using var process = Process.Start(start) ?? throw new InvalidOperationException("Worker failed to start");
        try
        {
            if (v1) await process.StandardInput.WriteLineAsync(JsonSerializer.Serialize(intent));
            if (action == "contend")
            {
                if (await process.StandardOutput.ReadLineAsync(guard.Token) != "ready") throw new InvalidOperationException("Worker not ready");
                if (Interlocked.Increment(ref contenders) == 2) ready.TrySetResult();
                await ready.Task.WaitAsync(guard.Token);
                await process.StandardInput.WriteLineAsync("go");
            }
            if (crash)
            {
                if ((checkpoint ?? action) == "committed")
                    await provider.WaitForPosts(action == "recover" ? 2 : 1).WaitAsync(guard.Token);
                else if (await process.StandardOutput.ReadLineAsync(guard.Token) != (checkpoint ?? action))
                    throw new InvalidOperationException("Missed crash checkpoint");
                if (process.HasExited) throw new InvalidOperationException("Worker exited before crash");
                process.Kill();
            }
            await process.WaitForExitAsync(guard.Token);
            if (crash == (process.ExitCode == 0)) throw new InvalidOperationException($"Unexpected worker exit {process.ExitCode} during {action}");
        }
        finally
        {
            if (!process.HasExited) process.Kill();
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(5));
        }
    }
    return new Run(server, directory, file, provider, journal, Launch);
}

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

enum Snapshot { Intact, Missing, ChangedBytes, WrongAmount }

sealed class Run(WebApplication server, DirectoryInfo directory, string file, Provider provider, Journal journal,
    Func<string, bool, string?, Task> launch) : IAsyncDisposable
{
    public Provider Provider => provider;
    public Journal Journal => journal;
    public Task Launch(string action, bool crash = false, string? checkpoint = null) => launch(action, crash, checkpoint);
    // Mutate only this disposable fixture, outside the journal's normal write path.
    public void InjectSnapshotFault(Snapshot fault)
    {
        using var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = file, Mode = SqliteOpenMode.ReadWrite, Pooling = false, DefaultTimeout = 1
        }.ToString());
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = fault switch
        {
            Snapshot.Missing => "UPDATE intent SET body=NULL,body_sha256=NULL",
            // Whitespace changes the bytes while preserving the business fields.
            Snapshot.ChangedBytes => "UPDATE intent SET body=CAST(body || x'20' AS BLOB)",
            // A valid snapshot from a different amount still cannot authorize this charge.
            Snapshot.WrongAmount => "UPDATE intent SET body=$body,body_sha256=$digest",
            _ => throw new ArgumentOutOfRangeException(nameof(fault))
        };
        if (fault == Snapshot.WrongAmount)
        {
            var original = provider.Effects.Single();
            var body = JsonSerializer.SerializeToUtf8Bytes(original with { Cents = original.Cents + 1 }, JsonSerializerOptions.Web);
            cmd.Parameters.AddWithValue("$body", body);
            cmd.Parameters.AddWithValue("$digest", System.Security.Cryptography.SHA256.HashData(body));
        }
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Failed to inject snapshot fault");
    }

    public async ValueTask DisposeAsync()
    {
        journal.Dispose();
        try { await server.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5)); }
        finally { directory.Delete(recursive: true); }
    }
}

// The provider outlives all worker processes. One merchant, region and currency.
// Verify the wire payload and model atomic deduplication only for the keyed contract.
sealed class Provider(Charge intent, int holdPost, bool? firstReportEmpty, int status, int lookupStatus)
{
    private readonly Dictionary<int, TaskCompletionSource> postSignals = [];
    public readonly TaskCompletionSource BothLookups = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public readonly TaskCompletionSource ReleaseLookups = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public readonly List<Settlement> Effects = [];
    public int Posts, Lookups;
    public bool Invalid;
    private byte[]? first;
    public bool FirstDiffersFromV2 => first is not null &&
        !first.AsSpan().SequenceEqual(ChargeRequest.Create(intent).Body.AsSpan());

    public Task WaitForPosts(int count)
    {
        lock (Effects)
        {
            if (Posts >= count) return Task.CompletedTask;
            if (!postSignals.TryGetValue(count, out var signal)) postSignals[count] = signal = new(TaskCreationOptions.RunContinuationsAsynchronously);
            return signal.Task;
        }
    }

    public async Task Handle(HttpContext context)
    {
        var request = context.Request;
        if (request.Method == "GET" && request.Path == $"/settlements/{intent.Reference}")
        {
            int lookupNumber;
            lock (Effects)
            {
                lookupNumber = ++Lookups;
                if (lookupNumber == 2) BothLookups.TrySetResult();
            }
            if (firstReportEmpty.HasValue) await ReleaseLookups.Task.WaitAsync(context.RequestAborted);
            Settlement[] report;
            lock (Effects) report = firstReportEmpty == true && lookupNumber == 1 ? [] : Effects.ToArray();
            context.Response.StatusCode = lookupStatus;
            if (lookupStatus != 200) report = [new Settlement(intent.Reference, intent.Cents)];
            await context.Response.WriteAsJsonAsync(report, context.RequestAborted);
            return;
        }

        using var content = new MemoryStream();
        await request.Body.CopyToAsync(content, context.RequestAborted);
        var body = content.ToArray();
        var entry = JsonSerializer.Deserialize<Settlement>(body, JsonSerializerOptions.Web);
        var key = request.Headers["Idempotency-Key"].SingleOrDefault();
        bool hold;
        lock (Effects)
        {
            Posts++;
            first ??= body;
            if (request.Method != "POST" || request.Path != "/charges" || key != intent.Key ||
                entry != new Settlement(intent.Reference, intent.Cents) || !body.SequenceEqual(first))
            {
                Invalid = true;
                context.Response.StatusCode = 409;
                return;
            }
            if (status != 201)
            {
                context.Response.StatusCode = status;
                return;
            }
            if (key is null || Effects.Count == 0) Effects.Add(entry);
            if (postSignals.TryGetValue(Posts, out var signal)) signal.TrySetResult();
            hold = Posts == holdPost;
        }
        if (hold) await Task.Delay(Timeout.Infinite, context.RequestAborted);
        context.Response.StatusCode = 201;
    }
}
