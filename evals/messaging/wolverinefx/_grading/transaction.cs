#:property PublishAot=false
#:package Testcontainers.PostgreSql@4.17.0
#:package Npgsql.EntityFrameworkCore.PostgreSQL@11.0.0
#:package WolverineFx@7.4.3
#:package WolverineFx.RuntimeCompilation@7.4.3
#:package WolverineFx.EntityFrameworkCore@7.4.3
#:package WolverineFx.Postgresql@7.4.3

// Opt-in Docker check. All SQL is confined to this disposable database.
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.Runtime.Routing;

await using var database = new PostgreSqlBuilder("postgres:18.6")
    .WithPassword(Guid.NewGuid().ToString("N"))
    .WithCreateParameterModifier(p =>
    {
        var bindings = p.HostConfig?.PortBindings?["5432/tcp"]
            ?? throw new InvalidOperationException("Missing PostgreSQL port binding");
        foreach (var binding in bindings)
            binding.HostIP = "127.0.0.1";
    })
    .Build();
using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(2));
await database.StartAsync(deadline.Token);
var sql = database.GetConnectionString();
await using var observer = new NpgsqlConnection(sql);
await observer.OpenAsync(deadline.Token);
await using var setup = new NpgsqlCommand("create table purchases (id integer primary key)", observer);
await setup.ExecuteNonQueryAsync(deadline.Token);

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    EnvironmentName = Environments.Development,
    DisableDefaults = true
});
builder.UseWolverine(opts =>
{
    opts.PersistMessagesWithPostgresql(sql);
    opts.Services.AddDbContextWithWolverineIntegration<OrdersDb>(o => o.UseNpgsql(sql));
    opts.Policies.AutoApplyTransactions();
});

using var host = builder.Build();
await host.StartAsync(deadline.Token);
try
{
    await using var scope = host.Services.CreateAsyncScope();
    var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
    if (bus.PreviewSubscriptions(new Shipment(1)).Count != 0)
        throw new Exception("The test needs a message with no route");

    await bus.InvokeAsync(new Purchase(1, RequireRoute: false), deadline.Token);
    await Verify(1, 1);
    try
    {
        await bus.InvokeAsync(new Purchase(2, RequireRoute: true), deadline.Token);
        throw new Exception("Expected routing failure");
    }
    catch (IndeterminateRoutesException)
    {
        await Verify(2, 0);
    }
}
finally
{
    await host.StopAsync();
}

async Task Verify(int id, long expected)
{
    await using var command = new NpgsqlCommand("select count(*) from purchases where id = $1", observer);
    command.Parameters.AddWithValue(id);
    var rows = (long)(await command.ExecuteScalarAsync(deadline.Token))!;
    if (rows != expected) throw new Exception($"Order {id} expected {expected} rows, saw {rows}");
    Console.WriteLine($"PASS order={id} committed={rows}");
}

public class OrdersDb(DbContextOptions<OrdersDb> options) : DbContext(options);
public record Purchase(int Id, bool RequireRoute);
public record Shipment(int Id);

public static class PurchaseHandler
{
    public static async Task Handle(Purchase order, OrdersDb db, IMessageContext context, CancellationToken ct)
    {
        if (db.Database.CurrentTransaction is null) throw new Exception("Expected transactional middleware");
        await db.Database.ExecuteSqlAsync($"insert into purchases values ({order.Id})", ct);
        var message = new Shipment(order.Id);
        if (order.RequireRoute) await context.SendAsync(message);
        else await context.PublishAsync(message);
    }
}
