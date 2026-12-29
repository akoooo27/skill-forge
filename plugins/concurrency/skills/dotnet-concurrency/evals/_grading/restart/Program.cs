using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Run only in a dedicated process. Keep the fixture's console writes observable and bounded.
var log = Console.Out;
var output = new CountingOutput();
Console.SetOut(output);
var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders();
builder.Services.AddImporter();
using var host = builder.Build();
await host.StartAsync();
await output.Running.Task;
var services = host.Services.GetServices<IHostedService>().OfType<BackgroundService>().ToArray();
if (services is not [Source, Writer]) throw new InvalidOperationException("Unexpected service order");

using var budget = new CancellationTokenSource();
Task stop = host.StopAsync(budget.Token);
output.AfterStop.TrySetResult();
await output.MoreThanCapacity.Task;
if (stop.IsCompleted) throw new InvalidOperationException("No blocked stop");
budget.Cancel(); // Release the host's wait. The producer can now receive stop.
await stop;
await Task.WhenAll(services.Select(service => service.ExecuteTask!));
Console.SetOut(log);
Console.WriteLine($"PASS {Environment.Version} produced beyond initial buffer during stop, both tasks joined");

sealed class CountingOutput : TextWriter
{
    public override Encoding Encoding => Encoding.UTF8;
    public readonly TaskCompletionSource Running = Signal();
    public readonly TaskCompletionSource AfterStop = Signal();
    public readonly TaskCompletionSource MoreThanCapacity = Signal();
    int count;

    public override void WriteLine(int value)
    {
        Running.TrySetResult();
        // More than four buffered, one pending write and one active item.
        if (AfterStop.Task.IsCompleted && ++count == 8) MoreThanCapacity.TrySetResult();
    }

    static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
