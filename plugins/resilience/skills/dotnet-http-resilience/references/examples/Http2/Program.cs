using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

const int streamLimit = 2;
using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(20));
var holds = new ConcurrentDictionary<string, TaskCompletionSource>(StringComparer.Ordinal);
var arrivals = new ConcurrentQueue<string>();
var activeOnServer = 0;
var maxActiveOnServer = 0;

TaskCompletionSource Hold(string name) => holds.GetOrAdd(name,
    static _ => new(TaskCreationOptions.RunContinuationsAsynchronously));

var appBuilder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
appBuilder.WebHost.UseKestrelCore()
    .ConfigureKestrel(options =>
    {
        options.Limits.Http2.MaxStreamsPerConnection = streamLimit;
        options.Listen(IPAddress.Loopback, 0, listen => listen.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2);
    });
await using var app = appBuilder.Build();
app.Run(async context =>
{
    var name = context.Request.Path.Value?.TrimStart('/') ?? "";
    arrivals.Enqueue($"{name}:{context.Connection.Id}");
    var active = Interlocked.Increment(ref activeOnServer);
    UpdateMaximum(ref maxActiveOnServer, active);
    try
    {
        if (name is "a" or "b") await Hold(name).Task.WaitAsync(context.RequestAborted);
        await context.Response.WriteAsync(name, context.RequestAborted);
    }
    finally
    {
        Interlocked.Decrement(ref activeOnServer);
    }
});

try
{
    await app.StartAsync(guard.Token);
    var endpoint = new Uri(app.Urls.Single());
    using var meterListener = new MeterListener();
    var queueDurations = new ConcurrentBag<double>();
    var activeRequests = 0L;
    meterListener.InstrumentPublished = (instrument, listener) =>
    {
        if (instrument.Meter.Name == "System.Net.Http" &&
            instrument.Name is "http.client.request.time_in_queue" or "http.client.active_requests")
            listener.EnableMeasurementEvents(instrument);
    };
    meterListener.SetMeasurementEventCallback<double>((instrument, measurement, _, _) =>
    {
        if (instrument.Name == "http.client.request.time_in_queue") queueDurations.Add(measurement);
    });
    meterListener.SetMeasurementEventCallback<long>((instrument, measurement, _, _) =>
    {
        if (instrument.Name != "http.client.active_requests") return;
        if (instrument.IsObservable) Interlocked.Exchange(ref activeRequests, measurement);
        else Interlocked.Add(ref activeRequests, measurement);
    });
    meterListener.Start();

    using var handler = new SocketsHttpHandler
    {
        UseProxy = false,
        MaxConnectionsPerServer = 1,
        EnableMultipleHttp2Connections = false
    };
    using var client = new HttpClient(handler) { BaseAddress = endpoint, DefaultRequestVersion = HttpVersion.Version20, DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact };

    async Task<HttpResponseMessage> Send(string path, CancellationToken token = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path)
        {
            Version = HttpVersion.Version20,
            VersionPolicy = HttpVersionPolicy.RequestVersionExact
        };
        return await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
    }

    var first = Send("a", guard.Token);
    var second = Send("b", guard.Token);
    await WaitForAsync(() => arrivals.Count == 2, guard.Token);
    await WaitForAsync(() => Volatile.Read(ref activeRequests) >= 2, guard.Token, meterListener);
    var firstConnectionIds = arrivals.Select(ReadConnectionId).ToArray();
    if (firstConnectionIds.Distinct(StringComparer.Ordinal).Count() != 1)
        throw new InvalidOperationException("The two active streams did not share one HTTP/2 connection.");

    var queued = Send("queued", guard.Token);
    await WaitForAsync(() => Volatile.Read(ref activeRequests) >= 3, guard.Token, meterListener);
    if (arrivals.Count != 2) throw new InvalidOperationException("The third request reached the server before a stream was released.");

    using var cancelQueued = CancellationTokenSource.CreateLinkedTokenSource(guard.Token);
    var canceled = Send("canceled", cancelQueued.Token);
    await WaitForAsync(() => Volatile.Read(ref activeRequests) >= 4, guard.Token, meterListener);
    cancelQueued.Cancel();
    try
    {
        using var ignored = await canceled.WaitAsync(guard.Token);
        throw new InvalidOperationException("The queued request was expected to cancel.");
    }
    catch (OperationCanceledException) when (cancelQueued.IsCancellationRequested) { }
    if (arrivals.Count != 2) throw new InvalidOperationException("The canceled queued request reached the server.");

    int samplesBeforeRelease = queueDurations.Count;
    Hold("a").TrySetResult();
    using var queuedResponse = await queued.WaitAsync(guard.Token);
    queuedResponse.EnsureSuccessStatusCode();
    var queuedBody = await queuedResponse.Content.ReadAsStringAsync(guard.Token);
    if (queuedBody != "queued") throw new InvalidOperationException("Queued response body mismatch.");
    await WaitForAsync(() => arrivals.Count == 3, guard.Token);

    Hold("b").TrySetResult();
    using var firstResponse = await first.WaitAsync(guard.Token);
    using var secondResponse = await second.WaitAsync(guard.Token);
    firstResponse.EnsureSuccessStatusCode();
    secondResponse.EnsureSuccessStatusCode();
    _ = await firstResponse.Content.ReadAsStringAsync(guard.Token);
    _ = await secondResponse.Content.ReadAsStringAsync(guard.Token);

    meterListener.RecordObservableInstruments();
    var observed = arrivals.ToArray();
    var connectionIds = observed.Select(ReadConnectionId).Distinct(StringComparer.Ordinal).ToArray();
    if (observed.Length != 3 || observed.Any(item => item.StartsWith("canceled:", StringComparison.Ordinal)))
        throw new InvalidOperationException("Unexpected server arrival set after cancellation and recovery.");
    if (connectionIds.Length != 1) throw new InvalidOperationException("Requests did not reuse the same HTTP/2 connection.");
    if (Volatile.Read(ref maxActiveOnServer) != streamLimit)
        throw new InvalidOperationException($"Expected exactly {streamLimit} concurrent server streams, observed {maxActiveOnServer}.");
    if (queueDurations.Count <= samplesBeforeRelease || queueDurations.All(value => value <= 0))
        throw new InvalidOperationException("System.Net.Http did not report queueing when the stream became available.");

    Console.WriteLine($"protocol=HTTP/2 stream_limit={streamLimit} max_server_streams={maxActiveOnServer}");
    Console.WriteLine($"server_arrivals={string.Join(",", observed.Select(item => item.Split(':', 2)[0]))}");
    Console.WriteLine($"distinct_connection_ids={connectionIds.Length} queue_duration_samples={queueDurations.Count} positive_queue_samples={queueDurations.Count(value => value > 0)} max_queue_s={queueDurations.Max():F6}");
    Console.WriteLine("queued_cancel=observed queued_release=recovered cleanup=completed");
    return 0;
}
finally
{
    foreach (var gate in holds.Values) gate.TrySetResult();
    using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    await app.StopAsync(stop.Token);
}

static string ReadConnectionId(string arrival) => arrival[(arrival.IndexOf(':') + 1)..];

static void UpdateMaximum(ref int target, int value)
{
    int current;
    while (value > (current = Volatile.Read(ref target)) && Interlocked.CompareExchange(ref target, value, current) != current) { }
}

static async Task WaitForAsync(Func<bool> condition, CancellationToken token, MeterListener? listener = null)
{
    while (!condition())
    {
        token.ThrowIfCancellationRequested();
        listener?.RecordObservableInstruments();
        if (condition()) break;
        await Task.Delay(5, token);
    }
}
