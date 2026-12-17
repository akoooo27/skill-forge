using Orders.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDataProtection();
builder.Services.AddSingleton<OrderStore>();
builder.Services.AddSingleton<IPaymentGateway, FakePaymentGateway>();
builder.Services.AddSingleton<IEmailSender, FakeEmailSender>();

var app = builder.Build();
app.MapControllers();
app.Run();
