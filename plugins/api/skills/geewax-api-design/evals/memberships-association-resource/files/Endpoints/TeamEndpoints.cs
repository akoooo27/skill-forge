using Teams.Api.Contracts;
using Teams.Api.Data;

namespace Teams.Api.Endpoints;

public static class TeamEndpoints
{
    public static void MapTeamEndpoints(this IEndpointRouteBuilder app)
    {
        var teams = app.MapGroup("/v1/teams");

        teams.MapGet("/", (int? maxPageSize, string? pageToken, WorkspaceStore store) =>
            Results.Ok(WorkspaceStore.Paginate(store.Teams.Values, t => t.Id, maxPageSize, pageToken)));

        teams.MapGet("/{teamId}", (string teamId, WorkspaceStore store) =>
            store.Teams.TryGetValue(teamId, out var t) ? Results.Ok(t) : Results.Problem("Team not found.", statusCode: 404));

        teams.MapPost("/", (CreateTeamRequest body, WorkspaceStore store) =>
        {
            var now = DateTimeOffset.UtcNow;
            var team = new Team(WorkspaceStore.NewId("team_"), body.DisplayName, body.Description, false, now, now);
            store.Teams[team.Id] = team;
            return Results.Created($"/v1/teams/{team.Id}", team);
        });

        teams.MapPatch("/{teamId}", (string teamId, UpdateTeamRequest body, WorkspaceStore store) =>
        {
            if (!store.Teams.TryGetValue(teamId, out var t)) return Results.Problem("Team not found.", statusCode: 404);
            var updated = t with
            {
                DisplayName = body.DisplayName ?? t.DisplayName,
                Description = body.Description ?? t.Description,
                UpdateTime = DateTimeOffset.UtcNow,
            };
            store.Teams[teamId] = updated;
            return Results.Ok(updated);
        });

        // State change as a custom method, not a PATCH of `archived`.
        teams.MapPost("/{teamId}:archive", (string teamId, WorkspaceStore store) =>
        {
            if (!store.Teams.TryGetValue(teamId, out var t)) return Results.Problem("Team not found.", statusCode: 404);
            var archived = t with { Archived = true, UpdateTime = DateTimeOffset.UtcNow };
            store.Teams[teamId] = archived;
            return Results.Ok(archived);
        });
    }
}
