using Agreements.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<AgreementStore>();

var app = builder.Build();
app.MapControllers();
app.Run();
