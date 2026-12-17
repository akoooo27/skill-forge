using Teams.Api.Data;

namespace Teams.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/v1/users");
        users.MapGet("/", (int? maxPageSize, string? pageToken, WorkspaceStore store) =>
            Results.Ok(WorkspaceStore.Paginate(store.Users.Values, u => u.Id, maxPageSize, pageToken)));
        users.MapGet("/{userId}", (string userId, WorkspaceStore store) =>
            store.Users.TryGetValue(userId, out var u) ? Results.Ok(u) : Results.Problem("User not found.", statusCode: 404));
    }
}
