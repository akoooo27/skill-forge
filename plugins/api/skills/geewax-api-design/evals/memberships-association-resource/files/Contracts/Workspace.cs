namespace Teams.Api.Contracts;

public sealed record User(string Id, string DisplayName, string Email, DateTimeOffset CreateTime);

public sealed record Team(string Id, string DisplayName, string? Description, bool Archived, DateTimeOffset CreateTime, DateTimeOffset UpdateTime);

public sealed record Page<T>(IReadOnlyList<T> Results, string NextPageToken);

public sealed record CreateTeamRequest(string DisplayName, string? Description);

// PATCH body: a null property means "leave unchanged".
public sealed record UpdateTeamRequest(string? DisplayName, string? Description);
