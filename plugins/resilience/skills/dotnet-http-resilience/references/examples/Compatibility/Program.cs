using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Net;
using System.Reflection;

var assembly = typeof(HttpRetryStrategyOptions).Assembly;
var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
var hasGuard = assembly.GetExportedTypes().SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public))
    .Any(m => m.Name == "DisableForUnsafeHttpMethods");
var hasBudget = typeof(HttpRetryStrategyOptions).GetProperty("RetryBudget") != null;
Console.WriteLine($"runtime={Environment.Version} package={version} methodGuard={hasGuard} budgetProperty={hasBudget}");
#if NET8_0
Check(Environment.Version.Major == 8 && !hasGuard && !hasBudget && version == "8.10.0");
#elif NET10_0
Check(Environment.Version.Major == 10 && hasGuard && !hasBudget && version == "10.11.1");
#elif NET11_0
Check(Environment.Version.Major == 11 && hasGuard && hasBudget && version == "11.1.0");
#endif

// Inert POST is a negative control, never point it at a provider.
await Verify("standard", HttpMethod.Post, 4);
await Verify("guarded", HttpMethod.Post, 1);
await Verify("guarded", HttpMethod.Get, 2);
await Verify("custom", HttpMethod.Get, 2);
await Verify("custom", HttpMethod.Post, 1);

static void Check(bool valid)
{
    if (!valid) throw new InvalidOperationException("Package or behavior differs from the tested matrix");
}

static async Task Verify(string mode, HttpMethod method, int expected)
{
    var probe = new Probe();
    var services = new ServiceCollection();
    var client = services.AddHttpClient("example").ConfigurePrimaryHttpMessageHandler(() => probe);
    if (mode == "standard") client.AddStandardResilienceHandler();
    else if (mode == "guarded")
        client.AddStandardResilienceHandler(options =>
        {
            options.Retry.MaxRetryAttempts = 1;
#if NET8_0
            // The pinned 8.x package lacks the helper. Allow only an agreed read and status.
            options.Retry.ShouldHandle = a => new(a.Context.GetRequestMessage()?.Method == HttpMethod.Get
                && a.Outcome.Result?.StatusCode == HttpStatusCode.ServiceUnavailable);
#else
            options.Retry.DisableForUnsafeHttpMethods();
#endif
        });
    else
        client.AddResilienceHandler("read", pipeline => pipeline.AddTimeout(TimeSpan.FromSeconds(2))
            .AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 1,
                ShouldHandle = a => new(a.Context.GetRequestMessage()?.Method == HttpMethod.Get &&
                    a.Outcome.Result?.StatusCode == HttpStatusCode.ServiceUnavailable)
            }));

    using var host = services.BuildServiceProvider();
    using var http = host.GetRequiredService<IHttpClientFactory>().CreateClient("example");
    using var request = new HttpRequestMessage(method, "https://only.invalid/test");
    using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(4));
    using var reply = await http.SendAsync(request, guard.Token);
    Console.WriteLine($"{mode} {method} sends={probe.Calls} timeout={http.Timeout}");
    Check(reply.StatusCode == HttpStatusCode.ServiceUnavailable && probe.Calls == expected);
    Check(http.Timeout == (mode == "custom" ? TimeSpan.FromSeconds(100) : Timeout.InfiniteTimeSpan));
}

sealed class Probe : HttpMessageHandler
{
    public int Calls { get; private set; }
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Calls++;
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            RequestMessage = request,
            Headers = { RetryAfter = new(TimeSpan.Zero) }
        });
    }
}
