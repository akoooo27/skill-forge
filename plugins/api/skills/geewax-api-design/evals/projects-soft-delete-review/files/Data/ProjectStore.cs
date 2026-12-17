using System.Collections.Concurrent;
using Projects.Api.Contracts;

namespace Projects.Api.Data;

public sealed class ProjectStore
{
    private readonly ConcurrentDictionary<string, Project> _projects = new();
    private readonly ConcurrentDictionary<string, string> _requestIds = new();

    public Project? Get(string id) => _projects.TryGetValue(id, out var p) ? p : null;

    public IReadOnlyList<Project> ListAfter(string? afterId, int count) =>
        _projects.Values
            .Where(p => afterId is null || string.CompareOrdinal(p.Id, afterId) > 0)
            .OrderBy(p => p.Id, StringComparer.Ordinal)
            .Take(count)
            .ToList();

    public void Put(Project project) => _projects[project.Id] = project;

    public bool Remove(string id) => _projects.TryRemove(id, out _);

    public string? ProjectForRequest(string requestId) => _requestIds.TryGetValue(requestId, out var id) ? id : null;

    public void RememberRequest(string requestId, string projectId) => _requestIds[requestId] = projectId;
}
