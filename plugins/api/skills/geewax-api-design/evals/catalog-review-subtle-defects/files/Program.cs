using Catalog.Api.Data;
using Catalog.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<CatalogStore>();

var app = builder.Build();
app.MapProductEndpoints();
app.Run();
