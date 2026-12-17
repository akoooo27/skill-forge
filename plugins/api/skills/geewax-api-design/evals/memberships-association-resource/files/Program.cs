using Teams.Api.Data;
using Teams.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<WorkspaceStore>();

var app = builder.Build();
app.MapUserEndpoints();
app.MapTeamEndpoints();
app.Run();
