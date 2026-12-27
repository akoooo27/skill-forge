var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/invoices/{id:int}", (int id) => new Billing.Invoice(id, "M4", 12m));
app.MapGet("/stock/{item}", (string item) => new Inventory.Stock(item, 7));
app.Run();
