using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using System.Net;

namespace Outbound.Tests;

internal sealed class Wire(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
    : HttpMessageHandler
{
    private int count;
    public int Attempts => Volatile.Read(ref count);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Interlocked.Increment(ref count);
        var response = await send(request, ct);
        response.RequestMessage = request;
        return response;
    }

    public static Task<HttpResponseMessage> Reply(HttpStatusCode status) =>
        Task.FromResult(new HttpResponseMessage(status));
}

internal sealed class Lab : IDisposable
{
    private readonly ServiceProvider provider;
    public FakeTimeProvider Clock { get; } = new();
    public IHttpClientFactory Factory => provider.GetRequiredService<IHttpClientFactory>();
    public Downloads Downloads => provider.GetRequiredService<Downloads>();
    public Reads Reads => new(Factory, Clock);
    public Payments Payments => new(Factory, Clock);

    public Lab(string name, Wire wire, int attemptMs = 350)
    {
        var services = new ServiceCollection();
        services.AddClients(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Catalog:AttemptMs"] = attemptMs.ToString(),
            ["Catalog:TotalMs"] = "850"
        }).Build(), Clock);
        services.AddHttpClient(name).ConfigurePrimaryHttpMessageHandler(() => wire);
        provider = services.BuildServiceProvider();
    }

    public void Dispose() => provider.Dispose();
}
