using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Outbound;

if (args.Length != 1 || !ushort.TryParse(args[0], out var port) || port == 0)
    throw new ArgumentException("Launch via run.py");

var services = new ServiceCollection();
services.AddClients(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Catalog:AttemptMs"] = "350", ["Catalog:TotalMs"] = "850"
}).Build(), TimeProvider.System);

var attempts = new List<int>(); // One sequential operation at a time.
var retryWait = new Stopwatch();
foreach (var name in new[] { "catalog", "partner", "payments", "inventory" })
{
    services.AddHttpClient(name, c => c.BaseAddress = new Uri("http://resilience.invalid/"))
        .ConfigurePrimaryHttpMessageHandler((handler, _) =>
            ((SocketsHttpHandler)handler).Proxy = new WebProxy(IPAddress.Loopback.ToString(), port))
        .AddHttpMessageHandler(() => new Observe(attempts, retryWait));
}

using var host = services.BuildServiceProvider();
using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var factory = host.GetRequiredService<IHttpClientFactory>();
var reads = new Reads(factory, TimeProvider.System);
var token = guard.Token;

void Check(string name, bool correct, params int[] expected)
{
    var statuses = string.Join(", ", attempts);
    if (!correct || !attempts.SequenceEqual(expected))
        throw new InvalidOperationException($"{name} failed. Observed [{statuses}]");
    Console.WriteLine($"{name} passed [{statuses}]");
    attempts.Clear();
}

var product = await reads.ProductAsync(42, token);
Check("Catalog recovers", product == new Product("42", "Lamp"), 503, 200);
try
{
    await reads.ProductAsync(99, token);
    throw new InvalidOperationException("Expected exhausted retry");
}
catch (HttpRequestException e) when (e.StatusCode == HttpStatusCode.ServiceUnavailable)
{
    Check("Catalog exhausts", true, 503, 503);
}

var poll = await reads.PollAsync(token);
Check("Partner waits for Retry-After", poll.Status == HttpStatusCode.OK &&
    retryWait.Elapsed >= TimeSpan.FromMilliseconds(990), 429, 200);

var row = new ChargeRow(new Charge(Guid.NewGuid(), 4200, null, default));
var payment = new Payments(factory, TimeProvider.System);
var outcome = await payment.SubmitAsync(row, false, token);
Check("Payment remains unknown", outcome == Outcome.Unknown, 503);

// Prove that the same route can deliver headers when given time.
var clock = Stopwatch.StartNew();
using (var control = factory.CreateClient("inventory"))
using (var response = await control.GetAsync("stock/1", token))
    Check("Inventory latency control", clock.ElapsedMilliseconds >= 790, 200);
clock.Restart();
try
{
    await reads.StockAsync(1, token);
    throw new InvalidOperationException("Expected inventory timeout");
}
catch (TimeoutException)
{
    Check("Inventory cancels before delayed headers",
        clock.ElapsedMilliseconds is >= 220 and < 800, 0);
}

// Inside the resilience handler so each send is visible. A zero means no headers arrived.
sealed class Observe(List<int> attempts, Stopwatch retryWait) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        retryWait.Stop();
        attempts.Add(0);
        var response = await base.SendAsync(request, token);
        attempts[^1] = (int)response.StatusCode;
        if (response.StatusCode == HttpStatusCode.TooManyRequests &&
            response.Headers.RetryAfter?.Delta == TimeSpan.FromSeconds(1)) retryWait.Restart();
        return response;
    }
}
