using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Outbound;

public record Product([property: JsonRequired] string Sku, [property: JsonRequired] string Name);
public record Availability([property: JsonRequired] int Quantity);
public record PollResult(HttpStatusCode Status, TimeSpan? RetryIn);

public sealed class Reads(IHttpClientFactory factory, TimeProvider clock)
{
    public async Task<Product> ProductAsync(int id, CancellationToken caller)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(1), clock);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(caller, deadline.Token);
        using var client = factory.CreateClient("catalog");
        using var response = await client.GetAsync($"products/{id}", linked.Token);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>(linked.Token)
            ?? throw new InvalidDataException("Missing product");
    }

    public async Task<Availability> StockAsync(int id, CancellationToken caller)
    {
        // The caller allocated 250 ms to this entire step, including the body.
        using var deadline = new CancellationTokenSource(TimeSpan.FromMilliseconds(250), clock);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(caller, deadline.Token);
        using var client = factory.CreateClient("inventory");
        try
        {
            using var response = await client.GetAsync($"stock/{id}",
                HttpCompletionOption.ResponseHeadersRead, linked.Token);
            response.EnsureSuccessStatusCode();
            await response.Content.LoadIntoBufferAsync(4096, linked.Token);
            return await response.Content.ReadFromJsonAsync<Availability>(linked.Token)
                ?? throw new InvalidDataException("Missing quantity");
        }
        catch (OperationCanceledException ex) when (!caller.IsCancellationRequested && deadline.IsCancellationRequested)
        {
            throw new TimeoutException("Inventory deadline elapsed", ex);
        }
    }

    // Contract: HEAD is safe and the only retry signal is 429 with a valid Retry-After.
    public async Task<PollResult> PollAsync(CancellationToken caller)
    {
        var budget = TimeSpan.FromSeconds(3);
        var attempt = TimeSpan.FromMilliseconds(800);
        var start = clock.GetTimestamp();
        using var deadline = new CancellationTokenSource(budget, clock);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(caller, deadline.Token);
        using var client = factory.CreateClient("partner");
        TimeSpan Remaining() => budget - clock.GetElapsedTime(start);

        async Task<PollResult> Once()
        {
            using var timeout = new CancellationTokenSource(attempt, clock);
            using var send = CancellationTokenSource.CreateLinkedTokenSource(linked.Token, timeout.Token);
            using var request = new HttpRequestMessage(HttpMethod.Head, "export");
            using var response = await client.SendAsync(request, send.Token);
            var header = response.Headers.RetryAfter;
            var wait = header?.Delta ?? (header?.Date - clock.GetUtcNow());
            return new(response.StatusCode, wait < TimeSpan.Zero ? TimeSpan.Zero : wait);
        }

        var first = await Once();
        if (first.Status != HttpStatusCode.TooManyRequests || first.RetryIn is not { } delay ||
            delay <= TimeSpan.Zero || delay > Remaining() - attempt)
            return first;

        await Task.Delay(delay, clock, linked.Token);
        linked.Token.ThrowIfCancellationRequested();
        return Remaining() >= attempt ? await Once() : first with { RetryIn = TimeSpan.Zero };
    }
}
