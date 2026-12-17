using System.Text;
using Lims.Api.Contracts;
using Lims.Api.Data;

namespace Lims.Api.Endpoints;

public static class SampleEndpoints
{
    private static readonly HashSet<string> Statuses =
        ["registered", "received", "in_testing", "reported", "discarded"];

    public static void MapSampleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/labs/{labId}/samples");

        // GET /v1/labs/{labId}/samples?maxPageSize=50&pageToken=...
        group.MapGet("/", (string labId, int? maxPageSize, string? pageToken, SampleStore store) =>
        {
            var size = maxPageSize ?? 50;
            if (size < 0) return Results.Problem("maxPageSize must not be negative.", statusCode: 400);
            size = Math.Min(size == 0 ? 50 : size, 500);
            string? after = null;
            if (!string.IsNullOrEmpty(pageToken))
            {
                try { after = Encoding.UTF8.GetString(Convert.FromBase64String(pageToken)); }
                catch (FormatException) { return Results.Problem("Invalid pageToken.", statusCode: 400); }
            }
            var page = store.ListAfter(labId, after, size + 1);
            var results = page.Take(size).ToList();
            var next = page.Count > size ? Convert.ToBase64String(Encoding.UTF8.GetBytes(results[^1].Id)) : "";
            return Results.Ok(new ListSamplesResponse(results, next));
        });

        // GET /v1/labs/{labId}/samples/{sampleId}
        group.MapGet("/{sampleId}", (string labId, string sampleId, SampleStore store) =>
            store.Get(labId, sampleId) is { } s ? Results.Ok(s) : Results.Problem("Sample not found.", statusCode: 404));

        // PATCH /v1/labs/{labId}/samples/{sampleId}
        group.MapPatch("/{sampleId}", (string labId, string sampleId, UpdateSampleRequest body, SampleStore store) =>
        {
            if (store.Get(labId, sampleId) is not { } s) return Results.Problem("Sample not found.", statusCode: 404);
            if (body.Status is not null && !Statuses.Contains(body.Status))
                return Results.Problem($"Unknown status '{body.Status}'.", statusCode: 400);
            if (s.Status == "discarded" && body.Status is not null && body.Status != "discarded")
                return Results.Problem("A discarded sample can't change status.", statusCode: 409);
            var updated = s with
            {
                Status = body.Status ?? s.Status,
                Notes = body.Notes ?? s.Notes,
                UpdateTime = DateTimeOffset.UtcNow,
            };
            store.Put(updated);
            return Results.Ok(updated);
        });
    }
}
