namespace Projects.Api.Contracts;

public sealed record Project(
    string Id,                 // "prj_" + 12 random base32 chars
    string Name,
    string? Description,
    string OwnerEmail,
    DateTimeOffset CreateTime,
    DateTimeOffset UpdateTime);

public sealed record ListProjectsResponse(IReadOnlyList<Project> Results, string NextPageToken);

public sealed record CreateProjectRequest(string Name, string? Description, string OwnerEmail, string? RequestId);

// PATCH body: a null property means "leave unchanged".
public sealed record UpdateProjectRequest(string? Name, string? Description, string? OwnerEmail);
