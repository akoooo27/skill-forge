using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Net;

namespace Outbound.Tests;

public class DefaultsTests
{
    [Fact]
    public void Check_package_defaults()
    {
        var o = new HttpStandardResilienceOptions();
        Assert.Equal(1000, o.RateLimiter.DefaultRateLimiterOptions.PermitLimit);
        Assert.Equal(0, o.RateLimiter.DefaultRateLimiterOptions.QueueLimit);
        Assert.Equal(TimeSpan.FromSeconds(30), o.TotalRequestTimeout.Timeout);
        Assert.Equal(3, o.Retry.MaxRetryAttempts);
        Assert.True(o.Retry.UseJitter);
        Assert.True(o.Retry.ShouldRetryAfterHeader);
        Assert.Equal(DelayBackoffType.Exponential, o.Retry.BackoffType);
        Assert.Equal(TimeSpan.FromSeconds(2), o.Retry.Delay);
        Assert.Null(o.Retry.MaxDelay);
        Assert.Equal(0.1, o.CircuitBreaker.FailureRatio);
        Assert.Equal(100, o.CircuitBreaker.MinimumThroughput);
        Assert.Equal(TimeSpan.FromSeconds(30), o.CircuitBreaker.SamplingDuration);
        Assert.Equal(TimeSpan.FromSeconds(5), o.CircuitBreaker.BreakDuration);
        Assert.Equal(TimeSpan.FromSeconds(10), o.AttemptTimeout.Timeout);
        var h = new HttpStandardHedgingResilienceOptions();
        Assert.Equal(1, h.Hedging.MaxHedgedAttempts);
        Assert.Equal(TimeSpan.FromSeconds(2), h.Hedging.Delay);
    }

    [Theory]
    [InlineData("standard", 4)]
    [InlineData("excluded", 1)]
    [InlineData("hedge", 2)]
    public async Task Count_sends_on_repeated_503(string name, int count)
    {
        var wire = new Wire((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            Headers = { RetryAfter = new(TimeSpan.Zero) }
        }));
        var services = new ServiceCollection();
        var builder = services.AddHttpClient(name).ConfigurePrimaryHttpMessageHandler(() => wire);
        if (name == "hedge") builder.AddStandardHedgingHandler();
        else if (name == "excluded") builder.AddStandardResilienceHandler(o => o.Retry.DisableFor(HttpMethod.Post));
        else builder.AddStandardResilienceHandler();

        using var sp = services.BuildServiceProvider();
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient(name);
        Assert.Equal(Timeout.InfiniteTimeSpan, client.Timeout);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        // Deliberate negative control. No external transport or real side effect.
        using var response = name == "hedge"
            ? await client.GetAsync("https://example.invalid/items", deadline.Token)
            : await client.PostAsync("https://example.invalid/orders", null, deadline.Token);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(count, wire.Attempts);
    }
}
