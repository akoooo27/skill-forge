using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Time.Testing;
using Polly;
using Polly.Registry;
using System.Diagnostics.Metrics;
using System.Net;

namespace Outbound.Tests;

public class PipelineTests
{
    [Fact]
    public async Task Generated_server_delay_can_exceed_local_max_delay()
    {
        var clock = new FakeTimeProvider();
        TimeSpan? selectedDelay = null;
        var wire = new Wire((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Headers = { RetryAfter = new(TimeSpan.FromSeconds(2)) }
        }));
        var services = new ServiceCollection();
        services.AddHttpClient("throttled").ConfigurePrimaryHttpMessageHandler(() => wire)
            .AddResilienceHandler("server-wait", pipeline =>
            {
                pipeline.TimeProvider = clock;
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 1,
                    MaxDelay = TimeSpan.FromMilliseconds(100),
                    OnRetry = args =>
                    {
                        selectedDelay = args.RetryDelay;
                        return default;
                    }
                });
            });

        using var sp = services.BuildServiceProvider();
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("throttled");
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(3), clock);
        var call = client.GetAsync("https://example.invalid/feed", deadline.Token);
        Assert.Equal(TimeSpan.FromSeconds(2), selectedDelay);
        clock.Advance(TimeSpan.FromMilliseconds(1999));
        Assert.Equal(1, wire.Attempts);
        clock.Advance(TimeSpan.FromMilliseconds(1));
        using var response = await call.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal(2, wire.Attempts);
    }

    [Fact]
    public async Task Method_guard_also_handles_response_loss()
    {
        var wire = new Wire((_, _) => throw new HttpRequestException(HttpRequestError.ResponseEnded));
        var services = new ServiceCollection();
        services.AddHttpClient("guarded").ConfigurePrimaryHttpMessageHandler(() => wire)
            .AddStandardResilienceHandler(o =>
            {
                o.Retry.Delay = TimeSpan.Zero;
                o.Retry.DisableForUnsafeHttpMethods();
            });
        using var sp = services.BuildServiceProvider();
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("guarded");
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.PostAsync("https://example.invalid/orders", null, deadline.Token));
        Assert.Equal(1, wire.Attempts);
    }

    [Fact]
    public async Task One_pipeline_execution_can_contain_two_attempts()
    {
        // Alternative to a retry handler. Only the delegate owns retries here.
        const string name = "feed-probe";
        int retries = 0;
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, source) =>
        {
            if (instrument.Meter.Name == "Polly" && instrument.Name == "resilience.polly.strategy.events")
                source.EnableMeasurementEvents(instrument);
        };
        listener.SetMeasurementEventCallback<int>((_, value, tags, _) =>
        {
            bool match = false, retry = false;
            foreach (var tag in tags)
            {
                if (tag.Key == "pipeline.name" && name.Equals(tag.Value)) match = true;
                if (tag.Key == "event.name" && "OnRetry".Equals(tag.Value)) retry = true;
            }
            if (match && retry) Interlocked.Add(ref retries, value);
        });
        listener.Start();

        var services = new ServiceCollection();
        services.AddResiliencePipeline<string, HttpResponseMessage>(name, builder =>
            builder.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 1,
                Delay = TimeSpan.Zero,
                ShouldHandle = args => new(args.Outcome.Result?.StatusCode == HttpStatusCode.BadGateway)
            }));
        using var sp = services.BuildServiceProvider();
        var pipeline = sp.GetRequiredService<ResiliencePipelineProvider<string>>()
            .GetPipeline<HttpResponseMessage>(name);
        int calls = 0;
        var wire = new Wire((_, _) => Wire.Reply(++calls == 1 ? HttpStatusCode.BadGateway : HttpStatusCode.OK));
        using var client = new HttpClient(wire);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        using var response = await pipeline.ExecuteAsync(async token =>
            await client.GetAsync("https://example.invalid/feed", token), deadline.Token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, wire.Attempts);
        Assert.Equal(1, retries);
    }
}
