using Profiles.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseStaticFiles();
app.MapUserEndpoints();
app.MapFallbackToFile("index.html");
app.Run();
