using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

const string clientName = "azure-storage-drill";

await DemonstrateAmplification();
await DemonstrateSingleRetryOwner();
await DemonstrateCancellation();

static async Task DemonstrateAmplification()
{
    // Azure retries each SDK request twice. The HTTP handler also retries twice,
    // so three SDK attempts each make three physical sends: 3 × 3 = 9.
    var transport = new ScriptedHandler(_ => Task.FromResult(Response(HttpStatusCode.ServiceUnavailable)));
    using var services = CreateServices(transport, resilienceRetries: 2);
    var client = CreateBlobClient(services, sdkRetries: 2);

    try
    {
        await client.GetPropertiesAsync();
        throw new InvalidOperationException("Expected the scripted 503 responses to exhaust retries.");
    }
    catch (Azure.RequestFailedException ex) when (ex.Status == 503)
    {
        Require(transport.SendCount == 9, $"Amplification expected 9 sends, got {transport.SendCount}.");
        Console.WriteLine($"amplified retries: SDK=2, HttpClient=2, physical sends={transport.SendCount} (expected 9)");
    }
}

static async Task DemonstrateSingleRetryOwner()
{
    var transport = new ScriptedHandler(attempt => Task.FromResult(
        attempt < 3 ? Response(HttpStatusCode.ServiceUnavailable) : Response(HttpStatusCode.OK, includeBlobHeaders: true)));
    using var services = CreateServices(transport, resilienceRetries: 2);
    var client = CreateBlobClient(services, sdkRetries: 0);

    await client.GetPropertiesAsync();
    Require(transport.SendCount == 3, $"Single owner expected 3 sends, got {transport.SendCount}.");
    Console.WriteLine($"single retry owner: SDK=0, HttpClient=2, physical sends={transport.SendCount} (expected 3)");
}

static async Task DemonstrateCancellation()
{
    using var cancellation = new CancellationTokenSource();
    var transport = new ScriptedHandler(_ =>
    {
        cancellation.Cancel();
        return Task.FromCanceled<HttpResponseMessage>(cancellation.Token);
    });
    using var services = CreateServices(transport, resilienceRetries: 2);
    var client = CreateBlobClient(services, sdkRetries: 2);

    try
    {
        await client.GetPropertiesAsync(cancellationToken: cancellation.Token);
        throw new InvalidOperationException("Expected caller cancellation.");
    }
    catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
    {
        Require(transport.SendCount == 1, $"Cancellation expected 1 send, got {transport.SendCount}.");
        Console.WriteLine($"guarded cancellation: physical sends={transport.SendCount} (expected 1)");
    }
}

static ServiceProvider CreateServices(HttpMessageHandler handler, int resilienceRetries)
{
    var services = new ServiceCollection();
    services.AddHttpClient(clientName)
        .ConfigurePrimaryHttpMessageHandler(() => handler)
        .AddStandardResilienceHandler(options =>
        {
            options.Retry.MaxRetryAttempts = resilienceRetries;
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
            options.Retry.DisableForUnsafeHttpMethods();
        });
    return services.BuildServiceProvider();
}

static BlobClient CreateBlobClient(IServiceProvider services, int sdkRetries)
{
    var httpClient = services.GetRequiredService<IHttpClientFactory>().CreateClient(clientName);
    var options = new BlobClientOptions
    {
        Transport = new HttpClientTransport(httpClient),
    };
    options.Retry.MaxRetries = sdkRetries;
    options.Retry.Delay = TimeSpan.Zero;
    options.Retry.MaxDelay = TimeSpan.Zero;
    return new BlobClient(new Uri("https://storage.example.invalid/container/blob"), options);
}

static HttpResponseMessage Response(HttpStatusCode statusCode, bool includeBlobHeaders = false)
{
    var response = new HttpResponseMessage(statusCode);
    if (includeBlobHeaders)
    {
        response.Headers.TryAddWithoutValidation("x-ms-blob-type", "BlockBlob");
        response.Headers.TryAddWithoutValidation("x-ms-creation-time", "Mon, 01 Jan 2024 00:00:00 GMT");
        response.Content = new ByteArrayContent([]);
    }

    return response;
}

static void Require(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

sealed class ScriptedHandler(Func<int, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    private int _sendCount;

    private static void RequireBlobMetadataRead(HttpRequestMessage request)
    {
        if (request.Method != HttpMethod.Head || request.RequestUri?.AbsolutePath != "/container/blob")
            throw new InvalidOperationException("Unexpected SDK request");
    }

    public int SendCount => Volatile.Read(ref _sendCount);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequireBlobMetadataRead(request);
        cancellationToken.ThrowIfCancellationRequested();
        var attempt = Interlocked.Increment(ref _sendCount);
        return respond(attempt);
    }
}
