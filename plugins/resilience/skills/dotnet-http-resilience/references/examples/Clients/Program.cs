using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Outbound;
using System.Net;
using System.Net.Http.Json;

var services = new ServiceCollection();
services.AddClients(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Catalog:AttemptMs"] = "350",
    ["Catalog:TotalMs"] = "850"
}).Build(), TimeProvider.System);

// Replace transports before resolving clients. No network or credentials needed.
var catalog = new Store();
services.AddHttpClient("catalog").ConfigurePrimaryHttpMessageHandler(() => catalog);
using var provider = services.BuildServiceProvider();
var reads = new Reads(provider.GetRequiredService<IHttpClientFactory>(), TimeProvider.System);
var product = await reads.ProductAsync(42, CancellationToken.None);
Console.WriteLine($"{product.Name} retrieved after {catalog.Attempts} attempts.");
return catalog.Attempts == 2 && product.Sku == "42" ? 0 : 1;

sealed class Store : HttpMessageHandler
{
    public int Attempts { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var response = ++Attempts == 1
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new Product("42", "Lamp")) };
        response.RequestMessage = request;
        return Task.FromResult(response);
    }
}
