using Lims.Api.Data;
using Lims.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<SampleStore>();

var app = builder.Build();
app.MapSampleEndpoints();
app.Run();
