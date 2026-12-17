using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Projects.Api.Contracts;
using Projects.Api.Data;

namespace Projects.Api.Controllers;

[ApiController]
[Route("v1/projects")]
public sealed class ProjectsController(ProjectStore store, PageTokens tokens) : ControllerBase
{
    [HttpGet]
    public ActionResult<ListProjectsResponse> List(int? maxPageSize, string? pageToken)
    {
        var size = maxPageSize ?? 25;
        if (size < 0) return Problem("maxPageSize must not be negative.", statusCode: 400);
        size = Math.Min(size == 0 ? 25 : size, 200);
        string? after = null;
        if (!string.IsNullOrEmpty(pageToken) && !tokens.TryUnprotect(pageToken, out after))
            return Problem("Invalid or expired pageToken.", statusCode: 400);
        var page = store.ListAfter(after, size + 1);
        var results = page.Take(size).ToList();
        var next = page.Count > size ? tokens.Protect(results[^1].Id) : "";
        return new ListProjectsResponse(results, next);
    }

    [HttpGet("{projectId}")]
    public ActionResult<Project> Get(string projectId) =>
        store.Get(projectId) is { } p ? p : Problem("Project not found.", statusCode: 404);

    [HttpPost]
    public ActionResult<Project> Create(CreateProjectRequest request)
    {
        if (request.RequestId is { } rid && store.ProjectForRequest(rid) is { } existingId && store.Get(existingId) is { } existing)
            return existing;
        var now = DateTimeOffset.UtcNow;
        var project = new Project("prj_" + NewId(), request.Name, request.Description, request.OwnerEmail, now, now);
        store.Put(project);
        if (request.RequestId is { } r) store.RememberRequest(r, project.Id);
        return CreatedAtAction(nameof(Get), new { projectId = project.Id }, project);
    }

    [HttpPatch("{projectId}")]
    public ActionResult<Project> Update(string projectId, UpdateProjectRequest request)
    {
        if (store.Get(projectId) is not { } p) return Problem("Project not found.", statusCode: 404);
        var updated = p with
        {
            Name = request.Name ?? p.Name,
            Description = request.Description ?? p.Description,
            OwnerEmail = request.OwnerEmail ?? p.OwnerEmail,
            UpdateTime = DateTimeOffset.UtcNow,
        };
        store.Put(updated);
        return updated;
    }

    [HttpDelete("{projectId}")]
    public IActionResult Delete(string projectId) =>
        store.Remove(projectId) ? NoContent() : Problem("Project not found.", statusCode: 404);

    private static string NewId() =>
        string.Concat(RandomNumberGenerator.GetBytes(12).Select(b => "abcdefghijkmnpqrstuvwxyz23456789"[b % 32]));
}
