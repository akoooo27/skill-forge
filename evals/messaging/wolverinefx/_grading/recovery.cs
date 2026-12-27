#:property PublishAot=false
#:package Testcontainers.PostgreSql@4.17.0
#:package WolverineFx@7.4.3
#:package WolverineFx.RuntimeCompilation@7.4.3
#:package WolverineFx.Postgresql@7.4.3

// Two disposable PostgreSQL stores and a simulated provider that outlives both hosts.
using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Persistence.Durability;
using Wolverine.Persistence.Durability.DeadLetterManagement;
using Wolverine.Postgresql;

using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
var ct = timeout.Token;
var provider = new Provider();
var all = new DeadLetterEnvelopeQuery { PageNumber = 1 };
const string file = "/tmp/letters.dump";
byte[] archive;
Guid selected, control;

await using (var original = Database())
{
    await original.StartAsync(ct);
    using var host = Receiver(original, fail: true);
    await host.StartAsync(ct);
    try
    {
        var letters = host.Services.GetRequiredService<IMessageStore>().DeadLetters;
        await using var scope = host.Services.CreateAsyncScope();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        await bus.SendAsync(new Charge("one"));
        await bus.SendAsync(new Charge("two"));
        while ((await letters.QueryAsync(all, ct)).TotalCount != 2) await Task.Delay(200, ct);
        selected = provider.Accepted["one"];
        control = provider.Accepted["two"];
        Check(selected != Guid.Empty && control != selected && provider.Effects == 2, "two original effects");
    }
    finally
    {
        await host.StopAsync(ct);
    }

    var dump = await original.ExecAsync(new[] { "pg_dump", "-U", "postgres", "-Fc", "--data-only",
        "-t", "wolverine.wolverine_dead_letters", "-f", file, "postgres" }, ct);
    if (dump.ExitCode != 0) throw new Exception(dump.Stderr);
    archive = await original.ReadFileAsync(file, ct);
}

// The first container is gone. Start a clean host to provision its own schema.
await using var replacement = Database();
await replacement.StartAsync(ct);
using var restored = Receiver(replacement, fail: false);
await restored.StartAsync(ct);
try
{
    var letters = restored.Services.GetRequiredService<IMessageStore>().DeadLetters;
    Check((await letters.QueryAsync(all, ct)).TotalCount == 0, "empty replacement store");
    await replacement.CopyAsync(archive, file, ct: ct);
    var restore = await replacement.ExecAsync(new[] { "pg_restore", "-U", "postgres",
        "--exit-on-error", "-d", "postgres", file }, ct);
    if (restore.ExitCode != 0) throw new Exception(restore.Stderr);
    var rows = await letters.QueryAsync(all, ct);
    Check(rows.TotalCount == 2 && rows.Envelopes.Select(x => x.Id).ToHashSet().SetEquals([selected, control]),
        "both original IDs recovered from the independent copy");

    var one = new DeadLetterEnvelopeQuery(new[] { selected }) { PageNumber = 1, Replayable = false };
    var page = await letters.QueryAsync(one, ct);
    Check(page.TotalCount == 1 && page.Envelopes.Single().Id == selected, "one eligible ID");
    var operation = await letters.ReplayMatchingAsync(one, ct);
    Check(operation.Affected == 1, "one row marked");
    while (provider.Completed.IsEmpty || (await letters.QueryAsync(all, ct)).TotalCount != 1)
        await Task.Delay(200, ct);
    Check((await letters.QueryAsync(all, ct)).Envelopes.Single().Id == control &&
        provider.Completed.Single() == "one" && provider.Attempts["two"] == 1, "control untouched");
    Check(provider.Attempts["one"] == 2 && provider.Effects == 2, "one retry, no second charge");
}
finally
{
    await restored.StopAsync();
}

static void Check(bool ok, string detail)
{
    if (!ok) throw new Exception(detail);
    Console.WriteLine($"PASS {detail}");
}

static PostgreSqlContainer Database() => new PostgreSqlBuilder("postgres:18.6")
    .WithPassword(Guid.NewGuid().ToString("N"))
    .WithCreateParameterModifier(p =>
    {
        var bindings = p.HostConfig?.PortBindings?["5432/tcp"]
            ?? throw new InvalidOperationException("Missing PostgreSQL port binding");
        foreach (var binding in bindings) binding.HostIP = "127.0.0.1";
    }).Build();

IHost Receiver(PostgreSqlContainer db, bool fail)
{
    var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
    {
        EnvironmentName = Environments.Development,
        DisableDefaults = true
    });
    builder.Services.AddSingleton(new Processor(provider, fail));
    builder.UseWolverine(opts =>
    {
        opts.PersistMessagesWithPostgresql(db.GetConnectionString());
        opts.Durability.Mode = DurabilityMode.Solo;
        opts.Policies.UseDurableLocalQueues();
        opts.Policies.OnException<AfterCharge>().MoveToErrorQueue();
        opts.Durability.ScheduledJobPollingTime = TimeSpan.FromMilliseconds(500);
    });
    return builder.Build();
}

public record Charge(string Key);
public record Processor(Provider Provider, bool Fail);
public class AfterCharge : Exception;
public class Provider
{
    public readonly ConcurrentDictionary<string, Guid> Accepted = new();
    public readonly ConcurrentDictionary<string, int> Attempts = new();
    public readonly ConcurrentQueue<string> Completed = new();
    public int Effects;
}

public static class ChargeHandler
{
    public static void Handle(Charge message, Envelope envelope, Processor processor)
    {
        var provider = processor.Provider;
        provider.Attempts.AddOrUpdate(message.Key, 1, (_, count) => count + 1);
        if (provider.Accepted.TryAdd(message.Key, envelope.Id))
            Interlocked.Increment(ref provider.Effects);
        if (processor.Fail) throw new AfterCharge();
        provider.Completed.Enqueue(message.Key);
    }
}
