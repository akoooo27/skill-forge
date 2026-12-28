// Trusted positive control for the checkout grader. Never stage this file with the broken fixture.
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

public enum Result { Confirmed, Declined, Unknown }
public record Intent(Guid Reference, long Cents);

public static class Checkout
{
    public static void Register(IServiceCollection services)
    {
        services.AddHttpClient("catalog", c => c.BaseAddress = new("https://catalog.invalid/"))
            .AddStandardResilienceHandler();
        services.AddHttpClient("charges", c => c.BaseAddress = new("https://processor.invalid/"))
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });
    }

    public static async Task<Result> SubmitAsync(IHttpClientFactory factory, Intent payment, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(2));
        using var client = factory.CreateClient("charges");
        using var request = new HttpRequestMessage(HttpMethod.Post, "charges") { Content = JsonContent.Create(payment) };
        try
        {
            using var reply = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            return reply.StatusCode switch
            {
                HttpStatusCode.Created => Result.Confirmed,
                HttpStatusCode.PaymentRequired => Result.Declined,
                _ => Result.Unknown
            };
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Result.Unknown; }
        catch (HttpRequestException) { ct.ThrowIfCancellationRequested(); return Result.Unknown; }
    }
}
