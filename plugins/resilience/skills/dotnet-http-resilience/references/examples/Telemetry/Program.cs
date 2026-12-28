using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using OpenTelemetry;
using Polly;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

const string queryCanary = "canary-query-71c9";
const string authCanary = "canary-auth-35df";
const string headerCanary = "canary-header-0a62";
const string bodyCanary = "canary-body-c1e8";
const string operationCanary = "canary-operation-f942";
var canaries = new[] { queryCanary, authCanary, headerCanary, bodyCanary, operationCanary };

var spans = new List<Activity>();
var metrics = new List<Metric>();
using var meter = new Meter("Telemetry.Drill", "1.0.0");
var logicalRequests = meter.CreateCounter<long>("drill.http.logical", "{request}");
var retries = meter.CreateCounter<long>("drill.http.retry", "{retry}");

// An independent exporter without redaction must trip both span and event checks.
var unsafeSpans = new List<Activity>();
using (var control = Sdk.CreateTracerProviderBuilder().AddSource("NegativeControl")
    .AddInMemoryExporter(unsafeSpans).Build())
using (var source = new ActivitySource("NegativeControl"))
using (var activity = source.StartActivity("control"))
{
    activity!.SetTag("operation.id", operationCanary);
    activity.AddEvent(new ActivityEvent("bad-event", tags: new ActivityTagsCollection
    {
        ["test.payload"] = bodyCanary
    }));
}
if (FindCanaries(unsafeSpans, canaries).Distinct().Count() != 2)
    throw new InvalidOperationException("Negative control failed to detect the span and event leaks.");

using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var serverAttempts = 0;
var appBuilder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
appBuilder.WebHost.UseKestrelCore().ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
await using var app = appBuilder.Build();
app.Run(async context =>
{
    var n = Interlocked.Increment(ref serverAttempts);
    if (context.Request.Query["search"] != queryCanary ||
        context.Request.Headers.Authorization != $"Bearer {authCanary}" ||
        context.Request.Headers["X-Debug-Canary"] != headerCanary)
        throw new InvalidOperationException("The synthetic canaries did not reach the server");
    context.Response.StatusCode = n == 1 ? 503 : 200;
    await context.Response.WriteAsync(bodyCanary, context.RequestAborted);
});
await app.StartAsync(guard.Token);
var endpoint = new Uri(app.Urls.Single());

var services = new ServiceCollection();
services.AddLogging();
var clientBuilder = services.AddHttpClient("drill", client => client.BaseAddress = endpoint)
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false });
clientBuilder
    .AddStandardResilienceHandler(options =>
    {
        options.Retry.MaxRetryAttempts = 1;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.UseJitter = false;
        options.Retry.ShouldHandle = a => new(a.Context.GetRequestMessage()?.Method == HttpMethod.Get &&
            a.Outcome.Result is { StatusCode: HttpStatusCode.ServiceUnavailable } r &&
            !r.Headers.Contains("Retry-After"));
        options.Retry.OnRetry = _ =>
        {
            retries.Add(1, new KeyValuePair<string, object?>("dependency", "demo"));
            return default;
        };
    });
clientBuilder.AddHttpMessageHandler(() => new AttemptActivityHandler());
using var provider = services.BuildServiceProvider();

using var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource("Telemetry.Drill")
    .AddSource("Telemetry.Drill.Attempts")
    .AddSource("Polly")
    .AddHttpClientInstrumentation()
    .AddProcessor(new RedactingProcessor())
    .AddInMemoryExporter(spans)
    .Build();
using var meterProvider = Sdk.CreateMeterProviderBuilder()
    .AddMeter("Telemetry.Drill", "Polly", "System.Net.Http")
    .AddInMemoryExporter(metrics)
    .Build();

using var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("drill");
using var logicalSource = new ActivitySource("Telemetry.Drill");
using (var logical = logicalSource.StartActivity("dependency.call", ActivityKind.Internal))
{
    if (logical is null) throw new InvalidOperationException("Logical span was not sampled.");
    logical.SetTag("operation.id", operationCanary);
    logical.AddEvent(new ActivityEvent("request.started", tags: new ActivityTagsCollection
    {
        ["dependency"] = "demo"
    }));
    logicalRequests.Add(1, new KeyValuePair<string, object?>("dependency", "demo"));

    using var request = new HttpRequestMessage(HttpMethod.Get,
        $"items?search={queryCanary}&operation={operationCanary}");
    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authCanary);
    request.Headers.Add("X-Debug-Canary", headerCanary);
    using var response = await client.SendAsync(request, guard.Token);
    response.EnsureSuccessStatusCode();
    if (await response.Content.ReadAsStringAsync(guard.Token) != bodyCanary)
        throw new InvalidOperationException("Expected synthetic response payload");
}

if (!tracerProvider.ForceFlush(3000) || !meterProvider.ForceFlush(3000))
    throw new InvalidOperationException("Exporter did not flush");

var attemptSpans = spans.Where(span => span.Source.Name == "Telemetry.Drill.Attempts").ToArray();
var logicalSpans = spans.Where(span => span.Source.Name == "Telemetry.Drill" && span.OperationName == "dependency.call").ToArray();
var httpSpans = spans.Where(span => span.Source.Name == "System.Net.Http").ToArray();
var failures = new List<string>();
if (serverAttempts != 2) failures.Add($"expected 2 loopback attempts, observed {serverAttempts}");
if (logicalSpans.Length != 1) failures.Add($"expected one logical span, observed {logicalSpans.Length}");
if (attemptSpans.Length != 2) failures.Add($"expected two inner handler attempt spans, observed {attemptSpans.Length}");
if (httpSpans.Length != 2) failures.Add($"expected two HTTP spans, observed {httpSpans.Length}");
if (logicalSpans.Length == 1 && (attemptSpans.Any(x => x.TraceId != logicalSpans[0].TraceId) || httpSpans.Any(x => x.TraceId != logicalSpans[0].TraceId)))
    failures.Add("logical, retry, and HTTP spans were not correlated by trace ID");
if (httpSpans.Any(http => !attemptSpans.Any(attempt => http.ParentSpanId == attempt.SpanId)))
    failures.Add("HTTP span missing parent attempt");
if (attemptSpans.Length == 2 && !attemptSpans.Select(x => x.GetTagItem("http.response.status_code")?.ToString())
    .SequenceEqual(["503", "200"]))
    failures.Add("attempt spans did not record the 503 then 200 outcomes");

var points = metrics.SelectMany(ReadPoints).ToArray();
var logicalPoint = points.SingleOrDefault(point => point.Name == "drill.http.logical");
var retryPoint = points.SingleOrDefault(point => point.Name == "drill.http.retry");
if (logicalPoint is null || logicalPoint.Value != 1) failures.Add("logical metric count was not 1");
if (retryPoint is null || retryPoint.Value != 1) failures.Add("retry metric count was not 1");
var pollyRetryEvents = points.Where(point => point.Name == "resilience.polly.strategy.events"
    && point.Tags.Any(tag => tag.Key == "event.name" && Equals(tag.Value, "OnRetry"))).ToArray();
if (pollyRetryEvents.Length != 1 || pollyRetryEvents.Sum(point => point.Value) != 1)
    failures.Add("actual Polly retry event metric was not exported exactly once");
var httpPoints = points.Where(point => point.Name == "http.client.request.duration").ToArray();
if (httpPoints.Sum(point => point.Value) != 2) failures.Add("expected exported HTTP request duration count of 2");
if (points.Any(point => point.Name.StartsWith("drill.http.", StringComparison.Ordinal) && point.Tags.Any(tag => tag.Key != "dependency" || !Equals(tag.Value, "demo"))
        || point.Name == "http.client.request.duration" && point.Tags.Any(tag => !AllowedHttpMetricTag(tag))))
    failures.Add("metric dimensions exceeded the low-cardinality allowlist");

var leaked = FindCanaries(spans, canaries).Concat(points.SelectMany(point => point.Tags).Select(tag => tag.Value?.ToString() ?? string.Empty)
    .Where(value => canaries.Any(value.Contains))).Distinct().ToArray();
if (leaked.Length > 0) failures.Add("A synthetic secret escaped into exported telemetry");

Console.WriteLine($"server_attempts={serverAttempts} logical_spans={logicalSpans.Length} attempt_spans={attemptSpans.Length} http_spans={httpSpans.Length}");
Console.WriteLine("metrics=" + string.Join(", ", points.Select(point => $"{point.Name}:{point.Value}")));
Console.WriteLine($"negative_control=detected canary_leaks={leaked.Length}");
if (failures.Count > 0) Console.Error.WriteLine("FAIL: " + string.Join("; ", failures));
return failures.Count == 0 ? 0 : 1;

static IEnumerable<MetricPoint> ReadPoints(Metric metric)
{
    var result = new List<MetricPoint>();
    foreach (ref readonly var point in metric.GetMetricPoints())
    {
        var value = metric.MetricType switch
        {
            MetricType.LongSum => point.GetSumLong(),
            MetricType.LongGauge => point.GetGaugeLastValueLong(),
            MetricType.Histogram => point.GetHistogramCount(),
            _ => 0
        };
        var tags = new List<KeyValuePair<string, object?>>();
        foreach (var tag in point.Tags) tags.Add(new(tag.Key, tag.Value));
        result.Add(new(metric.Name, value, tags.ToArray()));
    }
    return result;
}

static bool AllowedHttpMetricTag(KeyValuePair<string, object?> tag) =>
    tag.Key is "http.request.method" or "http.response.status_code" or "server.address" or "server.port" or "url.scheme"
        or "network.protocol.version" or "network.peer.address" or "http.connection.state"
        || tag.Key == "error.type" && tag.Value is string status && int.TryParse(status, out var code) && code is >= 100 and <= 599;

static IEnumerable<string> FindCanaries(IEnumerable<Activity> activities, string[] values)
{
    foreach (var activity in activities)
    {
        var strings = new List<string> { activity.DisplayName, activity.OperationName, activity.Source.Name };
        strings.AddRange(activity.TagObjects.Select(tag => tag.Value?.ToString() ?? string.Empty));
        strings.AddRange(activity.Events.Select(evt => evt.Name));
        strings.AddRange(activity.Baggage.Select(tag => tag.Value ?? string.Empty));
        strings.AddRange(activity.Events.SelectMany(evt => evt.Tags.Select(tag => tag.Value?.ToString() ?? string.Empty)));
        strings.AddRange(activity.Links.SelectMany(link => (link.Tags ?? []).Select(tag => tag.Value?.ToString() ?? string.Empty)));
        strings.Add(activity.StatusDescription ?? string.Empty);
        foreach (var value in strings)
            foreach (var canary in values)
                if (value.Contains(canary, StringComparison.Ordinal)) yield return canary;
    }
}

sealed record MetricPoint(string Name, long Value, KeyValuePair<string, object?>[] Tags);

sealed class AttemptActivityHandler : DelegatingHandler
{
    private static readonly ActivitySource Source = new("Telemetry.Drill.Attempts");

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var activity = Source.StartActivity("http.attempt", ActivityKind.Internal);
        activity?.SetTag("http.request.method", request.Method.Method);
        var response = await base.SendAsync(request, cancellationToken);
        activity?.SetTag("http.response.status_code", (int)response.StatusCode);
        return response;
    }
}

// This drill needs only these low-cardinality span attributes. Never rely on knowing a secret's value.
// Events, links, logs and metrics have separate collection paths. Avoid sensitive fields at the source.
sealed class RedactingProcessor : BaseProcessor<Activity>
{
    public override void OnEnd(Activity activity)
    {
        foreach (var tag in activity.TagObjects.ToArray())
            if (tag.Key is not ("http.request.method" or "http.response.status_code" or "network.protocol.version"))
                activity.SetTag(tag.Key, null);
    }
}
