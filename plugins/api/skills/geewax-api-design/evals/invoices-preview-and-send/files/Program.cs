using Billing.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<InvoiceStore>();
builder.Services.AddSingleton<IInvoiceMailer, LoggingInvoiceMailer>();

var app = builder.Build();
app.MapControllers();
app.Run();
