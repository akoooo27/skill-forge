using Fulmar.Notifications.Email;
using Fulmar.Notifications.Contracts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEmailDispatch(builder.Configuration);
var app = builder.Build();
app.MapPost("/preview", async (IEmailDispatch dispatch, CancellationToken ct) =>
{
    await dispatch.SendAsync("preview@example.test", "Preview", "body", ct);
    return Results.Accepted();
});
app.Run();
