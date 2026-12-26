"""Exercise local routes and discovery across two real assemblies on .NET 11."""
import os
from pathlib import Path
import subprocess
import tempfile

PROJECT = """<Project Sdk="Microsoft.NET.Sdk{sdk}">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  {references}
</Project>"""

REFERENCES = """<ItemGroup>
    <ProjectReference Include="../Processing/Processing.csproj" />
    <PackageReference Include="WolverineFx" Version="7.4.3" />
    <PackageReference Include="WolverineFx.RuntimeCompilation" Version="7.4.3" />
  </ItemGroup>"""

HANDLER = """namespace Processing;
public record IssueInvoice(int Id);
public interface IWriter { Task IssueAsync(int id); }
public static class InvoiceHandler
{
    public static Task Handle(IssueInvoice command, IWriter writer) => writer.IssueAsync(command.Id);
}
"""

HOST = r"""
using System.Collections.Concurrent;
using System.Net;
using Processing;
using Wolverine;
using Wolverine.Runtime.Routing;

int expected = int.Parse(args.Single());
var builder = WebApplication.CreateBuilder();
builder.WebHost.UseUrls("http://127.0.0.1:0");
builder.Services.AddSingleton<IWriter, Writer>();
builder.Host.UseWolverine(opts =>
{
    if (expected > 0) opts.Discovery.IncludeAssembly(typeof(InvoiceHandler).Assembly);
    if (expected == 2)
    {
        opts.PublishMessage<IssueInvoice>().ToLocalQueue("a");
        opts.PublishMessage<IssueInvoice>().ToLocalQueue("b");
    }
});
await using var app = builder.Build();
app.MapPost("/invoices/{id:int}", async (int id, IMessageBus bus) =>
{
    try { await bus.SendAsync(new IssueInvoice(id)); }
    catch (IndeterminateRoutesException) { return Results.StatusCode(503); }
    return Results.Accepted();
});
await app.StartAsync();
try
{
    await using var scope = app.Services.CreateAsyncScope();
    var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
    var writer = (Writer)scope.ServiceProvider.GetRequiredService<IWriter>();
    var command = new IssueInvoice(42);
    if (bus.PreviewSubscriptions(command).Count != expected)
        throw new Exception("Unexpected route count");
    if (expected == 0) await bus.PublishAsync(command);
    using var client = new HttpClient
    {
        BaseAddress = new Uri(app.Urls.Single()),
        Timeout = TimeSpan.FromSeconds(10)
    };
    using var response = await client.PostAsync("/invoices/42", null);
    if (response.StatusCode != (expected == 0 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.Accepted))
        throw new Exception($"Unexpected HTTP response {response.StatusCode}");
    if (!writer.Ids.IsEmpty) throw new Exception("Effect escaped the test gate");
    writer.Release();
    using var bound = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    while (writer.Ids.Count < expected) await Task.Delay(20, bound.Token);
    await app.StopAsync(bound.Token);
    if (writer.Ids.Count != expected || writer.Ids.Any(id => id != 42))
        throw new Exception("Unexpected effects");
    Console.WriteLine($"PASS routes={expected} status={(int)response.StatusCode} calls={writer.Ids.Count}");
}
finally { if (!app.Lifetime.ApplicationStopped.IsCancellationRequested) await app.StopAsync(); }

public class Writer : IWriter
{
    private readonly TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public ConcurrentQueue<int> Ids { get; } = new();
    public void Release() => _release.SetResult();
    public async Task IssueAsync(int id)
    {
        await _release.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Ids.Enqueue(id);
    }
}
"""


def main():
    env = {k: os.environ[k] for k in ("PATH", "HOME", "DOTNET_ROOT", "NUGET_PACKAGES",
                                      "SystemRoot", "TMP", "TEMP", "LANG") if k in os.environ}
    env.update(DOTNET_ENVIRONMENT="Development", DOTNET_NOLOGO="1")
    with tempfile.TemporaryDirectory() as tmp:
        library = Path(tmp) / "Processing"
        host = Path(tmp) / "Host"
        library.mkdir()
        host.mkdir()
        (library / "Processing.csproj").write_text(PROJECT.format(sdk="", references=""))
        (library / "Handler.cs").write_text(HANDLER)
        (host / "Host.csproj").write_text(PROJECT.format(sdk=".Web", references=REFERENCES))
        (host / "Program.cs").write_text(HOST)
        subprocess.run(["dotnet", "build"], cwd=host, env=env, check=True, timeout=240)
        for count in (0, 1, 2):
            subprocess.run(["dotnet", "bin/Debug/net11.0/Host.dll", str(count)],
                           cwd=host, env=env, check=True, timeout=60)


if __name__ == "__main__":
    main()
