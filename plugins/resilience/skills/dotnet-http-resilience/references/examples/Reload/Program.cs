using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;

using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(8));
var firstAttemptEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var releaseFirstAttempt = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var retryEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var releaseRetry = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var transport = new GatedTransport(async (attempt, cancellationToken) =>
{
    if (attempt == 1)
    {
        firstAttemptEntered.TrySetResult();
        await releaseFirstAttempt.Task.WaitAsync(cancellationToken);
        return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
    }

    if (attempt == 2)
    {
        retryEntered.TrySetResult();
        await releaseRetry.Task.WaitAsync(cancellationToken);
        return new HttpResponseMessage(HttpStatusCode.OK);
    }

    return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
});

var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Probe:MaxRetryAttempts"] = "1"
}).Build();
var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(configuration);
services.AddSingleton<RetryAllowance>(_ => new(2));
services.AddSingleton<PipelineControls>();
services.AddOptions<ProbeOptions>().BindConfiguration("Probe");
services.AddHttpClient("probe", client =>
    {
        client.BaseAddress = new Uri("https://probe.example.invalid/");
        client.Timeout = Timeout.InfiniteTimeSpan;
    })
    .ConfigurePrimaryHttpMessageHandler(() => transport)
    .SetHandlerLifetime(Timeout.InfiniteTimeSpan)
    .AddResilienceHandler("reload-probe", (pipeline, context) =>
    {
        context.EnableReloads<ProbeOptions>();
        var options = context.ServiceProvider.GetRequiredService<IOptionsMonitor<ProbeOptions>>().CurrentValue;
        if (options.MaxRetryAttempts is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(options.MaxRetryAttempts));
        var controls = context.ServiceProvider.GetRequiredService<PipelineControls>();
        var allowance = context.ServiceProvider.GetRequiredService<RetryAllowance>();
        var manualControl = new CircuitBreakerManualControl();
        var stateProvider = new CircuitBreakerStateProvider();
        controls.Add(manualControl, stateProvider);
        // Zero is an application setting. Polly retry requires a positive maximum.
        if (options.MaxRetryAttempts > 0)
        {
            pipeline.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = options.MaxRetryAttempts,
                Delay = TimeSpan.Zero,
                ShouldHandle = args => new(
                    args.Context.GetRequestMessage()?.Method == HttpMethod.Get &&
                    args.Outcome.Result?.StatusCode == HttpStatusCode.ServiceUnavailable && allowance.TrySpend())
            });
        }
        pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            ManualControl = manualControl,
            StateProvider = stateProvider,
            MinimumThroughput = 20,
            FailureRatio = 1,
            SamplingDuration = TimeSpan.FromSeconds(30),
            BreakDuration = TimeSpan.FromSeconds(5),
            ShouldHandle = args => new(args.Outcome.Result?.StatusCode == HttpStatusCode.ServiceUnavailable)
        });
    });

using var provider = services.BuildServiceProvider();
var monitor = provider.GetRequiredService<IOptionsMonitor<ProbeOptions>>();
var controls = provider.GetRequiredService<PipelineControls>();
using var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("probe");

var oldExecution = client.GetAsync("old", guard.Token);
await firstAttemptEntered.Task.WaitAsync(guard.Token);
releaseFirstAttempt.TrySetResult();
await retryEntered.Task.WaitAsync(guard.Token);

var oldPipeline = controls.Current;
await oldPipeline.ManualControl.IsolateAsync(guard.Token);
if (oldPipeline.StateProvider.CircuitState != CircuitState.Isolated)
    throw new InvalidOperationException("The old breaker did not enter the isolated state.");

configuration["Probe:MaxRetryAttempts"] = "0";
configuration.Reload();
if (monitor.CurrentValue.MaxRetryAttempts != 0 || controls.Count != 2)
    throw new InvalidOperationException("Options monitoring did not rebuild the resilience pipeline.");
if (controls.Current.StateProvider.CircuitState != CircuitState.Closed)
    throw new InvalidOperationException("The reloaded breaker did not start closed.");

releaseRetry.TrySetResult();
using (var oldResponse = await oldExecution.WaitAsync(guard.Token))
{
    if (oldResponse.StatusCode != HttpStatusCode.OK)
        throw new InvalidOperationException($"Old execution ended with {oldResponse.StatusCode}.");
}
if (transport.Attempts != 2 || oldPipeline.StateProvider.CircuitState != CircuitState.Isolated)
    throw new InvalidOperationException("The old execution did not finish on its original isolated pipeline.");
if (provider.GetRequiredService<RetryAllowance>().Remaining != 1)
    throw new InvalidOperationException("The singleton retry allowance was not spent by the old execution.");

var newPipeline = controls.Current;
using (var newResponse = await client.GetAsync("new", guard.Token))
{
    if (newResponse.StatusCode != HttpStatusCode.ServiceUnavailable)
        throw new InvalidOperationException($"New execution ended with {newResponse.StatusCode}.");
}
if (transport.Attempts != 3 || newPipeline.StateProvider.CircuitState != CircuitState.Closed)
    throw new InvalidOperationException("New options did not disable retry or preserve the new closed breaker.");

var budget = provider.GetRequiredService<RetryAllowance>();
if (budget.Remaining != 1)
    throw new InvalidOperationException("Disabled retries must not spend a token");

configuration["Probe:MaxRetryAttempts"] = "1";
configuration.Reload();
using var lastRetry = await client.GetAsync("retry-again", guard.Token);
if (lastRetry.StatusCode != HttpStatusCode.ServiceUnavailable || transport.Attempts != 5 || budget.Remaining != 0)
    throw new InvalidOperationException("Restored retries must use the remaining token");
using var depleted = await client.GetAsync("exhausted", guard.Token);
if (depleted.StatusCode != HttpStatusCode.ServiceUnavailable || transport.Attempts != 6)
    throw new InvalidOperationException("Rebuilding must not create a fresh allowance");

// A rejected replacement leaves the active pipeline in service. Test effective behavior.
var lastValid = controls.Current;
await lastValid.ManualControl.IsolateAsync(guard.Token);
configuration["Probe:MaxRetryAttempts"] = "99";
configuration.Reload();
if (monitor.CurrentValue.MaxRetryAttempts != 99) throw new InvalidOperationException("Expected changed raw options");
try
{
    using var ignored = await client.GetAsync("invalid", guard.Token);
    throw new InvalidOperationException("Invalid reload replaced the isolated breaker");
}
catch (BrokenCircuitException) when (transport.Attempts == 6) { }

Console.WriteLine("reload 1 -> off -> 1, in-flight sends=2, disabled=1, restored=2, depleted=1");
Console.WriteLine("old breaker isolated, replacement closed, invalid reload retained last isolation");

sealed class ProbeOptions
{
    public int MaxRetryAttempts { get; set; } = -1;
}

sealed class RetryAllowance(int capacity)
{
    private int _remaining = capacity;
    public int Remaining => Volatile.Read(ref _remaining);

    public bool TrySpend()
    {
        while (true)
        {
            var remaining = Volatile.Read(ref _remaining);
            if (remaining == 0) return false;
            if (Interlocked.CompareExchange(ref _remaining, remaining - 1, remaining) == remaining) return true;
        }
    }
}

sealed record Entry(CircuitBreakerManualControl ManualControl, CircuitBreakerStateProvider StateProvider);

sealed class PipelineControls
{
    private readonly List<Entry> _entries = [];
    public int Count { get { lock (_entries) return _entries.Count; } }
    public Entry Current { get { lock (_entries) return _entries[^1]; } }

    public void Add(CircuitBreakerManualControl manualControl, CircuitBreakerStateProvider stateProvider)
    {
        lock (_entries) _entries.Add(new(manualControl, stateProvider));
    }
}

sealed class GatedTransport(Func<int, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
{
    private int _attempts;
    public int Attempts => Volatile.Read(ref _attempts);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        send(Interlocked.Increment(ref _attempts), cancellationToken);
}
