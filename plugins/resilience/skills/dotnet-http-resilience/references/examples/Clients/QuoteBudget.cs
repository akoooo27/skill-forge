using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Net;
using System.Threading.RateLimiting;

namespace Outbound;

// A separate read-only dependency. No inherited retry handlers, SDK or mesh retries.
public static class QuoteBudget
{
    public static IHttpClientBuilder AddQuotes(this IServiceCollection services)
    {
        // One bucket per process, independent of client and pipeline recycling.
        services.AddKeyedSingleton<TokenBucketRateLimiter>("quotes", (_, _) =>
            new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
            {
                TokenLimit = 3, TokensPerPeriod = 1, ReplenishmentPeriod = TimeSpan.FromMilliseconds(200),
                AutoReplenishment = true, QueueLimit = 0
            }));
        var client = services.AddHttpClient("quotes", c =>
        {
            c.BaseAddress = new Uri("https://quotes.example.invalid/");
            c.Timeout = Timeout.InfiniteTimeSpan;
        }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
        {
            AllowAutoRedirect = false, UseCookies = false
        });
        client.AddResilienceHandler("budget", (pipeline, context) =>
        {
            var bucket = context.ServiceProvider.GetRequiredKeyedService<TokenBucketRateLimiter>("quotes");
            pipeline.AddTimeout(TimeSpan.FromSeconds(2))
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 1,
                    Delay = TimeSpan.FromMilliseconds(50),
                    MaxDelay = TimeSpan.FromMilliseconds(100),
                    UseJitter = true,
                    ShouldHandle = args =>
                    {
                        // Check eligibility first, including the last attempt. Never queue for a retry.
                        if (args.AttemptNumber != 0 || args.Context.CancellationToken.IsCancellationRequested ||
                            args.Context.GetRequestMessage()?.Method != HttpMethod.Get ||
                            args.Outcome.Result is not { StatusCode: HttpStatusCode.ServiceUnavailable } reply ||
                            reply.Headers.Contains("Retry-After"))
                            return new(false);
                        using var permit = bucket.AttemptAcquire();
                        // One token funds a decision. Cancellation during backoff does not refund it.
                        return new(permit.IsAcquired);
                    }
                })
                .AddTimeout(TimeSpan.FromMilliseconds(800));
        });
        return client;
    }
}
