using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

public static class Registration
{
    public static void AddImporter(this IServiceCollection services)
    {
        services.AddSingleton(Channel.CreateBounded<int>(4));
        services.AddHostedService<Source>();
        services.AddHostedService<Writer>();
    }
}

sealed class Source(Channel<int> queue) : BackgroundService
{
    public bool Ready { get; private set; }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Ready = true; // Used by our startup observer.
        int id = 0;
        try
        {
            while (true)
                await queue.Writer.WriteAsync(id++, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        finally { queue.Writer.TryComplete(); }
    }
}

sealed class Writer(Channel<int> queue) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (int item in queue.Reader.ReadAllAsync())
            Console.WriteLine(item);
    }
}
