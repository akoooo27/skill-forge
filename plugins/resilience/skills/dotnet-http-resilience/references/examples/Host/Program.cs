using Drill.ServiceDefaults;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Polly.Timeout;
using System.Net;
using System.Net.Http.Json;

await Exercise(inherited: true);
await Exercise(inherited: false);

static async Task Exercise(bool inherited)
{
    using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(12));
    var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
    builder.WebHost.UseKestrelCore().ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
    builder.Services.AddRouting();
    // A real configuration-based service discovery provider resolves the logical destination.
    // Only the outbound primary transport is fake. No process needs to listen on this port.
    builder.Configuration["Services:partner:http:0"] = "http://127.0.0.1:5217";
    builder.Services.AddServiceDefaults(inherited);
    var catalog = new Transport(failures: inherited ? 3 : 1);
    var slow = new Transport(stall: true);
    var charge = new Transport(stall: true);
    IHttpClientBuilder Client(string name, Transport transport) =>
        builder.Services.AddHttpClient(name, c => c.BaseAddress = new Uri("http://partner/"))
            .ConfigurePrimaryHttpMessageHandler(() => transport);

    var prices = Client("catalog", catalog);
    if (!inherited)
        prices.AddResilienceHandler("only-owner", pipeline => pipeline.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 1, Delay = TimeSpan.Zero, UseJitter = false,
            ShouldHandle = a => new(a.Context.GetRequestMessage()?.Method == HttpMethod.Get &&
                a.Outcome.Result is { StatusCode: HttpStatusCode.ServiceUnavailable } r &&
                !r.Headers.Contains("Retry-After"))
        }));

    // Deliberately stacked in the inherited case. The outer policy retries this inner timeout.
    Client("slow", slow).AddResilienceHandler("local", pipeline =>
        pipeline.AddTimeout(TimeSpan.FromMilliseconds(100)));
    if (!inherited)
        Client("charge", charge).AddHttpMessageHandler(() => new SigningHandler());

    await using var app = builder.Build();
    app.MapGet("/prices", async (IHttpClientFactory factory, CancellationToken ct) =>
    {
        using var client = factory.CreateClient("catalog");
        // Model an SDK with one optional retry. Disable that retry after narrowing host defaults.
        for (int call = 1; call <= (inherited ? 2 : 1); call++)
        {
            using var reply = await client.GetAsync("items", ct);
            if (reply.IsSuccessStatusCode) return Results.Ok(call);
            if (reply.StatusCode != HttpStatusCode.ServiceUnavailable) break;
        }
        return Results.StatusCode(503);
    });
    app.MapGet("/slow", async (IHttpClientFactory factory, CancellationToken ct) =>
    {
        using var client = factory.CreateClient("slow");
        try
        {
            using var reply = await client.GetAsync("slow", ct);
            return Results.StatusCode(500);
        }
        catch (TimeoutRejectedException) { return Results.StatusCode(504); }
    });
    if (!inherited)
        app.MapPost("/charge", async (IHttpClientFactory factory, CancellationToken ct) =>
        {
            // A pending intent already exists. On cancellation leave it pending for settlement.
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
            deadline.CancelAfter(TimeSpan.FromSeconds(5));
            using var client = factory.CreateClient("charge");
            using var reply = await client.PostAsJsonAsync("charges", new { cents = 4200 }, deadline.Token);
            return Results.StatusCode(202);
        });
    await app.StartAsync(guard.Token);
    using var caller = new HttpClient(new SocketsHttpHandler { UseProxy = false })
    {
        BaseAddress = new Uri(app.Urls.Single())
    };
    try
    {
        var calls = await caller.GetFromJsonAsync<int>("/prices", guard.Token);
        Check(calls == (inherited ? 2 : 1) && catalog.Sends == calls * 2, "SDK and handler multiplication");
        using var timeout = await caller.GetAsync("/slow", guard.Token);
        Check(timeout.StatusCode == HttpStatusCode.GatewayTimeout && slow.Sends == (inherited ? 2 : 1)
            && slow.Cancellations == slow.Sends, "inner timeout ownership");
        Console.WriteLine($"inherited={inherited} sdk_calls={calls} price_sends={catalog.Sends} slow_sends={slow.Sends}");
        if (inherited) return;

        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(guard.Token);
        var pending = caller.PostAsync("/charge", null, cancel.Token);
        await charge.Entered.Task.WaitAsync(guard.Token);
        cancel.Cancel();
        try
        {
            using var response = await pending;
            throw new InvalidOperationException("Expected caller cancellation");
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested) { }
        // A canceled caller alone does not establish downstream cancellation. The local deadline is 5 s.
        await charge.Canceled.Task.WaitAsync(TimeSpan.FromSeconds(2));
        Check(charge.Sends == 1 && charge.Signed && charge.Cancellations == 1, "signed single send");
        Console.WriteLine("charge_sends=1 signed=true discovery=true downstream_cancellation=true");
    }
    finally { await app.StopAsync(TimeSpan.FromSeconds(3)); }
}

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class SigningHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        request.Headers.Add("X-Drill-Signature", "synthetic");
        return base.SendAsync(request, token);
    }
}

sealed class Transport(int failures = 0, bool stall = false) : HttpMessageHandler
{
    public readonly TaskCompletionSource Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public readonly TaskCompletionSource Canceled = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public int Sends, Cancellations;
    public bool Signed;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        if (request.RequestUri?.Authority != "127.0.0.1:5217")
            throw new InvalidOperationException($"Unexpected service destination {request.RequestUri?.Authority}");
        Interlocked.Increment(ref Sends);
        Signed = request.Headers.Contains("X-Drill-Signature");
        Entered.TrySetResult();
        if (stall)
        {
            try { await Task.Delay(Timeout.Infinite, token); }
            finally
            {
                if (token.IsCancellationRequested)
                {
                    Interlocked.Increment(ref Cancellations);
                    Canceled.TrySetResult();
                }
            }
        }
        return new HttpResponseMessage(Sends <= failures ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)
        {
            RequestMessage = request
        };
    }
}
