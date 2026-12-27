using JasperFx;
using Wolverine;
using Wolverine.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWolverine();
builder.Services.AddWolverineHttp();
var app = builder.Build();
app.MapWolverineEndpoints();
app.MapGet("/lookup/{units:int}", (int units, IMessageBus bus, CancellationToken ct) =>
    bus.InvokeAsync<int>(new CountBins(units), ct));
return await app.RunJasperFxCommands(args);

public record CountBins(int Units);
public static class BinHandler
{
    public static int Handle(CountBins query) => checked(query.Units * 2);
}

public static class StockEndpoint
{
    [WolverineGet("/stock/{units}")]
    public static int Get(int units) => checked(units * 3);
}
