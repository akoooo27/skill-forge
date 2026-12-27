using Dispatch;

var builder = WebApplication.CreateBuilder(args);
var directory = builder.Configuration["DispatchDirectory"] ?? "dispatch-data";
Directory.CreateDirectory(directory);
builder.Services.AddSingleton(new Ledger(Path.Combine(directory, "dispatch.json")));
builder.Services.AddSingleton<ICourier>(new SimulatedCourier(Path.Combine(directory, "courier.json")));
builder.Services.AddSingleton<Relay>();
builder.Services.AddHostedService<Pump>();
var app = builder.Build();

app.MapPost("/dispatches", (Request request, Ledger ledger) =>
    ledger.Accept(request) switch
    {
        Decision.Invalid => Results.BadRequest(),
        Decision.Conflict => Results.Conflict(),
        Decision.Full => Results.UnprocessableEntity(),
        _ => Results.Accepted($"/dispatches/{request.Id}", ledger.Find(request.Id))
    });
app.MapGet("/dispatches/{id:guid}", (Guid id, Ledger ledger) =>
    ledger.Find(id) is { } item ? Results.Ok(item) : Results.NotFound());
app.Run();

internal sealed class Pump(Relay relay, ILogger<Pump> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var clock = new PeriodicTimer(TimeSpan.FromSeconds(2));
        while (await clock.WaitForNextTickAsync(stoppingToken))
            foreach (var id in relay.Flush())
                log.LogWarning("Unconfirmed collection {Id}. Retry on next tick", id);
    }
}
