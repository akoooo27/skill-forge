"""Compile the actual guide snippets in a disposable .NET 11 app. No broker or database."""
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile
import urllib.request

REFS = Path(__file__).resolve().parents[2] / "references"


def blocks(name):
    return re.findall(r"```csharp\n(.*?)\n```", (REFS / (name + ".md")).read_text(), re.S)


def application():
    # Supply the projects' surrounding declarations for the illustrative fragments.
    page, endpoint = blocks("requests")
    host, = blocks("integration")
    policy, = blocks("failures")
    ef, = blocks("consistency")
    query, = blocks("recovery")
    ef_imports, registration = ef.split("builder.Host.UseWolverine", 1)
    query_imports, inspection = query.split("\n\n", 1)
    host = host.replace("var app = builder.Build();", """builder.Services.AddWolverineHttp();
builder.Services.ConfigureWolverine(opts => opts.Policies.AddMiddleware<BinProbe>());
var app = builder.Build();
app.MapWolverineEndpoints();
app.MapGet("/probe", ([FromServices] WolverineOptions options) => new
{
    Mode = options.CodeGeneration.TypeLoadMode.ToString(), Visits = BinProbe.Visits
});""")
    return f"""
using Wolverine.Http;
using Wolverine.ErrorHandling;
using Wolverine.Persistence.Durability;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
{query_imports}
{ef_imports.replace("using Wolverine;", "")}
{host}

{endpoint}

// A stale generated adapter can still return BinView while skipping this middleware.
public class BinProbe
{{
    public static readonly System.Collections.Concurrent.ConcurrentQueue<int> Visits = new();
    public static void Before(FindBin query) => Visits.Enqueue(query.Id);
}}

public class TransientInventoryException : Exception;
public class InvalidInventoryException : Exception;
public record Shipment(int Id);
public class OrdersDb(DbContextOptions<OrdersDb> options) : DbContext(options);
public record SavePreference(Guid UserId, string Language);
public record SaveResult(bool Saved);

public class SettingsPage(IMessageBus bus) : PageModel
{{
    public record Form(string Language);
    public Form Input {{ get; set; }} = new("en");
    public async Task<IActionResult> Submit(Guid authorizedUserId)
    {{
        {page}
    }}
}}

// Compile only. No infrastructure is configured or touched by these methods.
public static class Fragments
{{
    public static void Configure(WebApplicationBuilder builder, string sql, string amqp)
    {{
        builder.Host.UseWolverine{registration}
    }}
    public static void Policy(WolverineOptions opts)
    {{
        {policy}
    }}
    public static async Task Inspect(IMessageStore store, Guid id, CancellationToken ct)
    {{
        {inspection}
    }}
}}
"""


def check_assets(assets, packages):
    target = assets["targets"]["net11.0"]
    for package in packages:
        name = package + "/7.4.3"
        for group in ("compile", "runtime"):
            files = target.get(name, {}).get(group, {})
            if not any(f.startswith("lib/net11.0/") and f.endswith(".dll") for f in files):
                raise RuntimeError(f"Expected a net11.0 {group} assembly for {name}, got {list(files)}")
        print("PASS", name, "net11.0 compile and runtime assets")


def main():
    packages = ["WolverineFx", "WolverineFx.Http", "WolverineFx.Postgresql",
                "WolverineFx.EntityFrameworkCore", "WolverineFx.RabbitMQ"]
    refs = "\n".join(f'<PackageReference Include="{p}" Version="7.4.3" />' for p in packages)
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        (folder / "Example.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk.Web">
 <PropertyGroup>
  <TargetFramework>net11.0</TargetFramework>
  <ImplicitUsings>enable</ImplicitUsings>
  <Nullable>enable</Nullable>
 </PropertyGroup>
 <ItemGroup>
  {refs}
  <PackageReference Include="WolverineFx.RuntimeCompilation" Version="7.4.3"
                    Condition="'$(Configuration)' == 'Debug'" />
  <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="11.0.0" />
 </ItemGroup>
</Project>""")
        (folder / "Program.cs").write_text(application())
        env = {k: os.environ[k] for k in ("PATH", "HOME", "DOTNET_ROOT", "NUGET_PACKAGES",
                                          "SystemRoot", "TMP", "TEMP", "LANG") if k in os.environ}
        env.update(DOTNET_ENVIRONMENT="Development", DOTNET_NOLOGO="1")
        subprocess.run(["dotnet", "run", "--", "codegen", "write"], cwd=folder, env=env,
                       timeout=240, check=True)
        subprocess.run(["dotnet", "publish", "-c", "Release", "-o", str(folder / "published")],
                       cwd=folder, env=env, timeout=240, check=True)
        check_assets(json.loads((folder / "obj/project.assets.json").read_text()), packages)
        publish = folder / "published"
        if (publish / "Wolverine.RuntimeCompilation.dll").exists():
            raise RuntimeError("Unexpected runtime compiler")
        env.update(DOTNET_ENVIRONMENT="Production", ASPNETCORE_URLS="http://127.0.0.1:0")
        with subprocess.Popen(["dotnet", "Example.dll"], cwd=publish, env=env,
                              stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True) as child:
            try:
                import threading
                timer = threading.Timer(60, child.kill)
                timer.start()
                for line in child.stdout:
                    print(line, end="")
                    match = re.search(r"Now listening on: (http://127\.0\.0\.1:\d+)", line)
                    if match:
                        break
                else:
                    raise RuntimeError("Host did not start")
                for path, expected in [
                    ("/bins/9", {"id": 9}),
                    ("/stock/17", {"value": 17}),
                    ("/probe", {"mode": "Static", "visits": [9]}),
                ]:
                    with urllib.request.urlopen(match[1] + path, timeout=15) as response:
                        if response.status != 200 or json.load(response) != expected:
                            raise RuntimeError(path)
                    print("PASS", path, expected)
            finally:
                timer.cancel()
                if child.poll() is None:
                    child.terminate()
                try:
                    child.wait(timeout=10)
                except subprocess.TimeoutExpired:
                    child.kill()
                    raise


if __name__ == "__main__":
    main()
