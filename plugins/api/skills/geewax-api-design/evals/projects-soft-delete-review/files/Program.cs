using Projects.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDataProtection();
builder.Services.AddSingleton<ProjectStore>();
builder.Services.AddSingleton<PageTokens>();

var app = builder.Build();
app.MapControllers();
app.Run();
