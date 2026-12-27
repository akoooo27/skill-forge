var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RentalDb>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("db")));
builder.Services.AddScoped<IInventory, InventoryService>();
builder.Services.AddScoped<IOrders, OrderService>();
var app = builder.Build();
app.MapPost("/checkout", async (CheckoutRequest req, IOrders orders) => Results.Ok(await orders.Place(req)));
app.Run();
