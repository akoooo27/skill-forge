using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Net;

namespace Outbound;

public sealed class CatalogLimits
{
    public int AttemptMs { get; init; }
    public int TotalMs { get; init; }
}

public static class Registration
{
    public static void AddClients(this IServiceCollection services, IConfiguration config,
        TimeProvider clock)
    {
        // Validate this startup snapshot before creating any clients.
        var limits = config.GetRequiredSection("Catalog").Get<CatalogLimits>()
            ?? throw new ArgumentException("Missing catalog limits");
        if (limits.AttemptMs < 100 || limits.TotalMs > 900 ||
            2L * limits.AttemptMs + 100 > limits.TotalMs)
            throw new ArgumentException("Catalog needs two attempts plus 100 ms within 900 ms.");

        IHttpClientBuilder Client(string name) => services.AddHttpClient(name, c =>
        {
            c.BaseAddress = new Uri($"https://{name}.example.invalid/");
            c.Timeout = Timeout.InfiniteTimeSpan; // Call sites also supply a deadline.
            c.MaxResponseContentBufferSize = 64 * 1024;
        }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            ConnectTimeout = TimeSpan.FromSeconds(1),
            PooledConnectionLifetime = TimeSpan.FromMinutes(3),
            MaxConnectionsPerServer = 16
        }).SetHandlerLifetime(Timeout.InfiniteTimeSpan);

        Client("catalog").AddResilienceHandler("lookup", pipeline =>
        {
            pipeline.AddTimeout(TimeSpan.FromMilliseconds(limits.TotalMs))
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 1,
                    Delay = TimeSpan.FromMilliseconds(50),
                    MaxDelay = TimeSpan.FromMilliseconds(100),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    ShouldHandle = args => new(
                        args.Context.GetRequestMessage()?.Method == HttpMethod.Get &&
                        args.Outcome.Result is { StatusCode: HttpStatusCode.ServiceUnavailable } r &&
                        !r.Headers.Contains("Retry-After"))
                })
                .AddTimeout(TimeSpan.FromMilliseconds(limits.AttemptMs));
        });

        // Fresh service collection. No inherited HTTP policies, implicit redirects or SDK retries.
        Client("payments");
        Client("inventory");
        Client("partner");
        Client("exports");
        services.AddSingleton(sp => new Downloads(sp.GetRequiredService<IHttpClientFactory>(), clock));

        // Only GET /items and POST /orders use this client.
        Client("mixed").AddStandardResilienceHandler(o =>
        {
            o.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(3);
            o.AttemptTimeout.Timeout = TimeSpan.FromSeconds(1);
            o.RateLimiter.DefaultRateLimiterOptions.PermitLimit = 12;
            o.Retry.MaxRetryAttempts = 1;
            o.Retry.Delay = TimeSpan.FromMilliseconds(80);
            o.Retry.MaxDelay = TimeSpan.FromMilliseconds(200);
            o.Retry.ShouldHandle = args => new(
                args.Outcome.Result is { StatusCode: HttpStatusCode.ServiceUnavailable } r &&
                !r.Headers.Contains("Retry-After"));
            o.Retry.DisableForUnsafeHttpMethods(); // Wrap the final predicate.
        });

        Client("ratings").AddResilienceHandler("isolate", pipeline =>
        {
            pipeline.TimeProvider = clock;
            pipeline.AddConcurrencyLimiter(permitLimit: 2, queueLimit: 0)
                .AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    MinimumThroughput = 4,
                    FailureRatio = 0.75,
                    SamplingDuration = TimeSpan.FromSeconds(10),
                    BreakDuration = TimeSpan.FromSeconds(5)
                })
                .AddTimeout(TimeSpan.FromSeconds(1));
        });
    }
}
