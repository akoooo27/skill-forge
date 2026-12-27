using Fulmar.Notifications.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fulmar.Notifications.Email;

public static class EmailRegistration
{
    public static IServiceCollection AddEmailDispatch(this IServiceCollection services, IConfiguration config)
    {
        var host = config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host)) throw new InvalidOperationException("Smtp:Host is required");
        services.AddSingleton<IEmailDispatch>(new SmtpEmailDispatch(host));
        return services;
    }
}
