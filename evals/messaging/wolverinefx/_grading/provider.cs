#:property PublishAot=false
#:package WolverineFx@7.4.3
#:package WolverineFx.RuntimeCompilation@7.4.3

// A simulated provider with a ten-tick key lifetime. No external service or actual email.
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    EnvironmentName = Environments.Development,
    DisableDefaults = true
});
builder.Services.AddSingleton<ReceiptProvider>();
builder.UseWolverine(opts => opts.EnableRemoteInvocation = false);
using var host = builder.Build();
await host.StartAsync();
try
{
    var provider = host.Services.GetRequiredService<ReceiptProvider>();
    async Task<Outcome> Attempt(Receipt request)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        return await bus.InvokeAsync<Outcome>(request);
    }

    var first = new Receipt("tenant1:payment1:receipt");
    try
    {
        await Attempt(first with { LoseReply = true });
        throw new Exception("Expected a lost reply");
    }
    catch (LostReplyException)
    {
        Check(provider.Effects == 1, "acceptance happened before the reply was lost");
    }

    var retry = await Attempt(first);
    Check(!retry.Sent && provider.Effects == 1, "unexpired key suppressed a repeat");
    provider.Now = 10;
    var late = await Attempt(first);
    Check(late.Sent && provider.Effects == 2, "expired key allowed a repeat");

    foreach (var atomic in new[] { false, true })
    {
        // Both invocations must observe a miss before either may accept.
        provider.Pair = new BarrierPair();
        var request = new Receipt($"tenant1:payment2:receipt:{atomic}", Atomic: atomic);
        var before = provider.Effects;
        var results = await Task.WhenAll(Attempt(request), Attempt(request))
            .WaitAsync(TimeSpan.FromSeconds(10));
        var expected = atomic ? 1 : 2;
        Check(provider.Effects - before == expected && results.Count(r => r.Sent) == expected,
            $"concurrent submissions with atomic={atomic} produced {expected} effect(s)");
    }
}
finally
{
    await host.StopAsync();
}

static void Check(bool condition, string detail)
{
    if (!condition) throw new Exception(detail);
    Console.WriteLine($"PASS {detail}");
}

public record Receipt(string Key, bool LoseReply = false, bool Atomic = true);
public record Outcome(bool Sent);
public sealed class LostReplyException : Exception;

public static class ReceiptHandler
{
    public static async Task<Outcome> Handle(Receipt request, ReceiptProvider provider)
    {
        var result = await provider.Accept(request);
        if (request.LoseReply) throw new LostReplyException();
        return result;
    }
}

public sealed class BarrierPair
{
    private int _arrivals;
    private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task Meet()
    {
        if (Interlocked.Increment(ref _arrivals) == 2) _ready.TrySetResult();
        return _ready.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }
}

public sealed class ReceiptProvider
{
    private readonly Dictionary<string, int> _expiry = new();
    public int Now { get; set; }
    public int Effects { get; private set; }
    public BarrierPair? Pair { get; set; }

    private bool Seen(string key) => _expiry.TryGetValue(key, out var until) && Now < until;

    public async Task<Outcome> Accept(Receipt request)
    {
        lock (_expiry)
        {
            if (Seen(request.Key)) return new(false);
        }

        if (Pair is { } pair) await pair.Meet();

        lock (_expiry)
        {
            if (request.Atomic && Seen(request.Key)) return new(false);
            Effects++;
            _expiry[request.Key] = Now + 10;
            return new(true);
        }
    }
}
