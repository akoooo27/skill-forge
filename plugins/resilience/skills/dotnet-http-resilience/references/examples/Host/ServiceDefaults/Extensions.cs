using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace Drill.ServiceDefaults;

// Two snapshots of the shared defaults. Real applications should keep just the chosen configuration.
public static class Extensions
{
    public static void AddServiceDefaults(this IServiceCollection services, bool inheritedRetry)
    {
        services.AddServiceDiscovery();
        services.ConfigureHttpClientDefaults(client =>
        {
            if (inheritedRetry)
                client.AddStandardResilienceHandler(options =>
                {
                    options.Retry.MaxRetryAttempts = 1;
                    options.Retry.Delay = TimeSpan.Zero; // Deterministic fault injection.
                    options.Retry.UseJitter = false;
                });
            client.AddServiceDiscovery();
        });
    }
}
