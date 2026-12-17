using Profiles.Api.Contracts;

namespace Profiles.Api.Endpoints;

public static class UserEndpoints
{
    private static readonly List<UserDto> Users =
    [
        new("u1", "Ana Pereira", "ana@example.com", "Platform"),
        new("u2", "Bo Lindqvist", "bo@example.com", "Payments"),
    ];

    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/api/users");

        users.MapGet("/", () => Users);

        users.MapGet("/{id}", (string id) =>
            Users.FirstOrDefault(u => u.Id == id) is { } user ? Results.Ok(user) : Results.NotFound());

        return app;
    }
}
