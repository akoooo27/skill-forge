using Shelf.Api.Data;
using Shelf.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ShelfStore>();

var app = builder.Build();
app.MapAuthorEndpoints();
app.MapPublisherEndpoints();
app.Run();
