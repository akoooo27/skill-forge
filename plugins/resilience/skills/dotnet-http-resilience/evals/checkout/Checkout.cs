using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

public enum Result { Confirmed, Declined, Unknown }
public record Intent(Guid Reference, long Cents);

public static class Checkout
{
    public static void Register(IServiceCollection services)
    {
        services.ConfigureHttpClientDefaults(client => client.AddStandardResilienceHandler());
        services.AddHttpClient("catalog", c => c.BaseAddress = new("https://catalog.invalid/"));
        services.AddHttpClient("charges", c => c.BaseAddress = new("https://processor.invalid/"));
    }

    public static async Task<Result> SubmitAsync(IHttpClientFactory factory, Intent payment, CancellationToken ct)
    {
        using var client = factory.CreateClient("charges");
        try
        {
            using var response = await client.PostAsJsonAsync("charges", payment, ct);
            return response.IsSuccessStatusCode ? Result.Confirmed : Result.Declined;
        }
        catch (HttpRequestException) { return Result.Declined; }
    }
}
