using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
using System.Net;

namespace Outbound.Tests;

// Exercise the registered SocketsHttpHandler. A replacement primary handler
// cannot demonstrate redirect handling or socket failures on a real connection.
public class TransportTests
{
    [Theory]
    [InlineData(201, Outcome.Confirmed)]
    [InlineData(402, Outcome.Declined)]
    public async Task Final_status_survives_a_stalled_optional_receipt(int status, Outcome expected)
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var intent = NewCharge();
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var server = await StartAsync(async context =>
        {
            await context.Request.Body.CopyToAsync(Stream.Null, context.RequestAborted);
            context.Response.StatusCode = status;
            context.Response.ContentLength = 2;
            await context.Response.WriteAsync("x", context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
            await release.Task.WaitAsync(guard.Token);
            await context.Response.WriteAsync("y", context.RequestAborted);
        }, guard.Token);
        using var host = ClientHost(server);

        try
        {
            var result = await Submit(host, new ChargeRow(intent), guard.Token);
            Assert.Equal(expected, result);
        }
        finally { release.TrySetResult(); }
    }

    [Fact]
    public async Task Abort_after_commit_does_not_repeat_an_unkeyed_charge()
    {
        var ledger = new ConcurrentQueue<(Guid, long)>();
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var server = await StartAsync(async context =>
        {
            var charge = await context.Request.ReadFromJsonAsync<PostedCharge>(context.RequestAborted);
            ledger.Enqueue((charge!.Reference, charge.Cents));
            context.Abort();
        }, guard.Token);
        using var host = ClientHost(server);
        var intent = NewCharge();
        var row = new ChargeRow(intent);

        Assert.Equal(Outcome.Unknown, await Submit(host, row, guard.Token));
        Assert.Equal(Outcome.Unknown, await Submit(host, row, guard.Token, recover: true));
        Assert.Equal((intent.Reference, intent.Cents), Assert.Single(ledger));
    }

    [Theory]
    [InlineData(307)]
    [InlineData(308)]
    public async Task Payment_redirect_must_not_forward_the_post(int status)
    {
        var paths = new ConcurrentQueue<string>();
        using var guard = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var server = await StartAsync(async context =>
        {
            await context.Request.Body.CopyToAsync(Stream.Null, context.RequestAborted);
            paths.Enqueue($"{context.Request.Method} {context.Request.Path}");
            if (context.Request.Path == "/charges")
            {
                context.Response.StatusCode = status;
                context.Response.Headers.Location = "/other";
            }
            else context.Response.StatusCode = 201;
        }, guard.Token);
        using var host = ClientHost(server);

        Assert.Equal(Outcome.Unknown, await Submit(host, new ChargeRow(NewCharge()), guard.Token));
        Assert.Equal("POST /charges", Assert.Single(paths));
    }

    private sealed record PostedCharge(Guid Reference, long Cents);
    private static Charge NewCharge() => new(Guid.NewGuid(), 4200, null, default);

    private static Task<Outcome> Submit(ServiceProvider host, ChargeRow row, CancellationToken token,
        bool recover = false) =>
        new Payments(host.GetRequiredService<IHttpClientFactory>(), TimeProvider.System)
            .SubmitAsync(row, recover, token);

    private static async Task<WebApplication> StartAsync(RequestDelegate serve, CancellationToken token)
    {
        var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
        builder.WebHost.UseKestrelCore().ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 0));
        var server = builder.Build();
        server.Run(serve);
        await server.StartAsync(token);
        return server;
    }

    private static ServiceProvider ClientHost(WebApplication server)
    {
        var services = new ServiceCollection();
        services.AddClients(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Catalog:AttemptMs"] = "350",
            ["Catalog:TotalMs"] = "850"
        }).Build(), TimeProvider.System);
        services.AddHttpClient("payments", c => c.BaseAddress = new Uri(server.Urls.Single()))
            .ConfigurePrimaryHttpMessageHandler((handler, _) => ((SocketsHttpHandler)handler).UseProxy = false);
        return services.BuildServiceProvider();
    }
}
