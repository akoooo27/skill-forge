using System.Net;
using System.Net.Http.Headers;
using Polly.CircuitBreaker;
using Polly.RateLimiting;
using Polly.Timeout;
using static System.Net.HttpStatusCode;

namespace Outbound.Tests;

public class ReadTests
{
    [Theory]
    [InlineData(ServiceUnavailable, 2)]
    [InlineData(BadRequest, 1)]
    [InlineData(Unauthorized, 1)]
    [InlineData(TooManyRequests, 1)]
    public async Task Catalog_returns_last_failure(HttpStatusCode status, int attempts)
    {
        var wire = new Wire((_, _) => Wire.Reply(status));
        using var lab = new Lab("catalog", wire);
        var error = await Assert.ThrowsAsync<HttpRequestException>(() => lab.Reads.ProductAsync(42, default));
        Assert.Equal(status, error.StatusCode);
        Assert.Equal(attempts, wire.Attempts);
    }

    [Fact]
    public void Reject_impossible_catalog_budget() =>
        Assert.Throws<ArgumentException>(() => new Lab("catalog", new Wire((_, _) => Wire.Reply(OK)), 500));

    [Theory]
    [InlineData("GET", 2)]
    [InlineData("POST", 1)]
    public async Task Mixed_filters_writes(string method, int attempts)
    {
        var wire = new Wire((_, _) => Wire.Reply(ServiceUnavailable));
        using var lab = new Lab("mixed", wire);
        using var client = lab.Factory.CreateClient("mixed");
        using var request = new HttpRequestMessage(new HttpMethod(method), method == "GET" ? "items" : "orders");
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(4));
        using var response = await client.SendAsync(request, deadline.Token);
        Assert.Equal(ServiceUnavailable, response.StatusCode);
        Assert.Equal(attempts, wire.Attempts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Throttle_waits_for_both_header_forms(bool date)
    {
        var now = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var hint = date ? new RetryConditionHeaderValue(now.AddSeconds(1))
                        : new RetryConditionHeaderValue(TimeSpan.FromSeconds(1));
        var wire = Throttle(hint);
        using var lab = new Lab("partner", wire);
        Assert.Equal(now, lab.Clock.GetUtcNow());
        var poll = lab.Reads.PollAsync(default);
        lab.Clock.Advance(TimeSpan.FromMilliseconds(999));
        Assert.Equal(1, wire.Attempts);
        lab.Clock.Advance(TimeSpan.FromMilliseconds(1));
        Assert.Equal(OK, (await poll.WaitAsync(TimeSpan.FromSeconds(2))).Status);
        Assert.Equal(2, wire.Attempts);
    }

    [Fact]
    public async Task Throttle_defers_when_next_attempt_cannot_fit()
    {
        var wire = Throttle(new RetryConditionHeaderValue(TimeSpan.FromSeconds(10)));
        using var lab = new Lab("partner", wire);
        var result = await lab.Reads.PollAsync(default).WaitAsync(TimeSpan.FromSeconds(2));
        Assert.Equal(new PollResult(TooManyRequests, TimeSpan.FromSeconds(10)), result);
        Assert.Equal(1, wire.Attempts);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalid")]
    [InlineData("-1")]
    [InlineData("0")]
    [InlineData("Fri, 31 Dec 1999 23:59:59 GMT")]
    public async Task No_immediate_retry_for_unusable_or_zero_hint(string? hint)
    {
        var wire = new Wire((_, _) =>
        {
            var response = new HttpResponseMessage(TooManyRequests);
            if (hint is not null) response.Headers.TryAddWithoutValidation("Retry-After", hint);
            return Task.FromResult(response);
        });
        using var lab = new Lab("partner", wire);
        var poll = await lab.Reads.PollAsync(default).WaitAsync(TimeSpan.FromSeconds(2));
        Assert.Equal(TooManyRequests, poll.Status);
        Assert.Equal(1, wire.Attempts);
    }

    [Fact]
    public async Task Caller_stops_backoff()
    {
        var wire = Throttle(new RetryConditionHeaderValue(TimeSpan.FromSeconds(1)));
        using var lab = new Lab("partner", wire);
        using var caller = new CancellationTokenSource();
        var poll = lab.Reads.PollAsync(caller.Token);
        caller.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => poll.WaitAsync(TimeSpan.FromSeconds(2)));
        lab.Clock.Advance(TimeSpan.FromSeconds(5));
        Assert.Equal(1, wire.Attempts);
    }

    private static Wire Throttle(RetryConditionHeaderValue hint)
    {
        int calls = 0;
        return new Wire((_, _) => ++calls == 1
            ? Task.FromResult(new HttpResponseMessage(TooManyRequests) { Headers = { RetryAfter = hint } })
            : Wire.Reply(OK));
    }

    [Fact]
    public async Task Missing_quantity_is_not_a_zero_inventory_result()
    {
        var wire = new Wire((_, _) => Task.FromResult(new HttpResponseMessage(OK)
        {
            Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
        }));
        using var lab = new Lab("inventory", wire);
        await Assert.ThrowsAsync<System.Text.Json.JsonException>(() => lab.Reads.StockAsync(1, default));
        Assert.Equal(1, wire.Attempts);
    }

    [Fact]
    public async Task Deadline_includes_body_after_fast_headers()
    {
        var body = new StalledBody();
        var wire = new Wire((_, _) => Task.FromResult(new HttpResponseMessage(OK) { Content = body }));
        using var lab = new Lab("inventory", wire);
        var pending = lab.Reads.StockAsync(1, default);
        lab.Clock.Advance(TimeSpan.FromMilliseconds(249));
        Assert.False(pending.IsCompleted);
        lab.Clock.Advance(TimeSpan.FromMilliseconds(1));
        await Assert.ThrowsAsync<TimeoutException>(() => pending.WaitAsync(TimeSpan.FromSeconds(2)));
        Assert.True(body.Cancelled);
        Assert.Equal(1, wire.Attempts);
    }

    private sealed class StalledBody : HttpContent
    {
        public bool Cancelled { get; private set; }
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
        protected override Task SerializeToStreamAsync(Stream s, TransportContext? c) =>
            throw new InvalidOperationException("Body must receive cancellation");

        protected override async Task SerializeToStreamAsync(Stream s, TransportContext? c, CancellationToken token)
        {
            try { await Task.Delay(Timeout.InfiniteTimeSpan, token); }
            finally { Cancelled = token.IsCancellationRequested; }
        }
    }

    [Fact]
    public async Task Third_request_shed_and_two_stalls_cancelled()
    {
        var wire = new Wire(async (_, ct) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return new HttpResponseMessage(OK);
        });
        using var lab = new Lab("ratings", wire);
        using var client = lab.Factory.CreateClient("ratings");
        var first = client.GetAsync("a");
        var second = client.GetAsync("b");
        Assert.Equal(2, wire.Attempts);
        await Assert.ThrowsAsync<RateLimiterRejectedException>(() => client.GetAsync("c"));
        Assert.Equal(2, wire.Attempts);
        lab.Clock.Advance(TimeSpan.FromSeconds(1));
        foreach (var task in new[] { first, second })
            await Assert.ThrowsAsync<TimeoutRejectedException>(() => task.WaitAsync(TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public async Task Failed_probe_reopens_the_circuit()
    {
        var wire = new Wire((_, _) => Wire.Reply(ServiceUnavailable));
        using var lab = new Lab("ratings", wire);
        using var client = lab.Factory.CreateClient("ratings");
        for (int i = 0; i < 4; i++)
        {
            using var response = await client.GetAsync("score");
            Assert.Equal(ServiceUnavailable, response.StatusCode);
        }
        lab.Clock.Advance(TimeSpan.FromSeconds(6));
        using var probe = await client.GetAsync("score");
        Assert.Equal(ServiceUnavailable, probe.StatusCode);
        await Assert.ThrowsAsync<BrokenCircuitException>(() => client.GetAsync("score"));
        Assert.Equal(5, wire.Attempts);
    }

    [Fact]
    public async Task Circuit_shared_across_clients_then_successful_probe()
    {
        int calls = 0;
        var wire = new Wire((_, _) => Wire.Reply(++calls <= 4 ? ServiceUnavailable : OK));
        using var lab = new Lab("ratings", wire);
        for (int i = 0; i < 4; i++)
        {
            using var client = lab.Factory.CreateClient("ratings");
            using var response = await client.GetAsync("score");
            Assert.Equal(ServiceUnavailable, response.StatusCode);
        }
        using var next = lab.Factory.CreateClient("ratings");
        await Assert.ThrowsAsync<BrokenCircuitException>(() => next.GetAsync("score"));
        Assert.Equal(4, wire.Attempts);
        lab.Clock.Advance(TimeSpan.FromSeconds(6));
        using var probe = await next.GetAsync("score");
        using var normal = await next.GetAsync("score");
        Assert.Equal(OK, probe.StatusCode);
        Assert.Equal(OK, normal.StatusCode);
        Assert.Equal(6, wire.Attempts);
    }
}
