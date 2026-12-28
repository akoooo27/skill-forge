using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Threading.RateLimiting;

namespace Outbound.Tests;

public class BudgetTests
{
    [Fact]
    public async Task Concurrent_calls_share_three_retries_and_keep_the_last_failure()
    {
        const int originals = 60;
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(6));
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var wire = new Wire(async (_, ct) =>
        {
            await release.Task.WaitAsync(ct);
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        });
        using var host = Build(wire);
        var factory = host.GetRequiredService<IHttpClientFactory>();

        async Task Call()
        {
            using var client = factory.CreateClient("quotes");
            using var response = await client.GetAsync("spot", guard.Token);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        }

        var calls = Enumerable.Range(0, originals).Select(_ => Call()).ToArray();
        Assert.Equal(originals, wire.Attempts);
        release.SetResult();
        await Task.WhenAll(calls);
        Assert.Equal(originals + 3, wire.Attempts);
        await Call();
        Assert.Equal(originals + 4, wire.Attempts); // New original still admitted, no retry.
        var bucket = host.GetRequiredKeyedService<TokenBucketRateLimiter>("quotes");
        var stats = bucket.GetStatistics()!;
        Assert.Equal(3, stats.TotalSuccessfulLeases);
        Assert.Equal(originals - 3 + 1, stats.TotalFailedLeases);
        Assert.Equal(0, stats.CurrentQueuedCount);
        // Explicit refill uses a real clock. Wait only until capacity returns, under a guard.
        while (bucket.GetStatistics()!.CurrentAvailablePermits == 0)
        {
            await Task.Delay(10, guard.Token);
            bucket.TryReplenish();
        }
        await Call();
        Assert.Equal(originals + 6, wire.Attempts);
    }

    [Fact]
    public async Task Ineligible_requests_do_not_spend_capacity()
    {
        var wire = new Wire((request, _) =>
        {
            var reply = new HttpResponseMessage(request.RequestUri!.AbsolutePath == "/bad"
                ? HttpStatusCode.BadRequest : HttpStatusCode.ServiceUnavailable);
            if (request.RequestUri.AbsolutePath == "/wait")
                reply.Headers.RetryAfter = new(TimeSpan.FromSeconds(10));
            return Task.FromResult(reply);
        });
        using var host = Build(wire);
        using var client = host.GetRequiredService<IHttpClientFactory>().CreateClient("quotes");
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(4));
        using var write = await client.PostAsync("spot", null, guard.Token);
        using var wait = await client.GetAsync("wait", guard.Token);
        using var bad = await client.GetAsync("bad", guard.Token);
        Assert.Equal(3, wire.Attempts);
        var bucket = host.GetRequiredKeyedService<TokenBucketRateLimiter>("quotes");
        Assert.Equal(3, bucket.GetStatistics()!.CurrentAvailablePermits);
    }

    [Fact]
    public async Task Registered_bucket_refills_automatically_and_survives_client_recreation()
    {
        var services = new ServiceCollection();
        var wire = new Wire((_, _) => Wire.Reply(HttpStatusCode.ServiceUnavailable));
        services.AddQuotes().ConfigurePrimaryHttpMessageHandler(() => wire);
        using var host = services.BuildServiceProvider();
        var bucket = host.GetRequiredKeyedService<TokenBucketRateLimiter>("quotes");
        Assert.True(bucket.IsAutoReplenishing);
        Assert.Equal(TimeSpan.FromMilliseconds(200), bucket.ReplenishmentPeriod);
        Assert.Equal(3, bucket.GetStatistics()!.CurrentAvailablePermits);
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        for (var i = 0; i < 2; i++)
        {
            using var client = host.GetRequiredService<IHttpClientFactory>().CreateClient("quotes");
            using var reply = await client.GetAsync("spot", guard.Token);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, reply.StatusCode);
        }
        Assert.Equal(4, wire.Attempts);
        Assert.Equal(2, bucket.GetStatistics()!.TotalSuccessfulLeases);
        while (bucket.GetStatistics()!.CurrentAvailablePermits < 3)
            await Task.Delay(10, guard.Token);
    }

    private static ServiceProvider Build(Wire wire)
    {
        var services = new ServiceCollection();
        services.AddQuotes().ConfigurePrimaryHttpMessageHandler(() => wire);
        // Stop the wall clock from refilling the bucket during the contention check.
        services.AddKeyedSingleton<TokenBucketRateLimiter>("quotes", (_, _) =>
            new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
            {
                TokenLimit = 3, TokensPerPeriod = 1, ReplenishmentPeriod = TimeSpan.FromMilliseconds(200),
                AutoReplenishment = false, QueueLimit = 0
            }));
        return services.BuildServiceProvider();
    }
}
