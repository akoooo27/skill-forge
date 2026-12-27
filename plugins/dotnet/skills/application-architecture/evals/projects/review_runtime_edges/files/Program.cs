using Dispatch.Orders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<OrderHandler>();
var app = builder.Build();
app.MapGet("/health", () => "ok");
app.Run();
