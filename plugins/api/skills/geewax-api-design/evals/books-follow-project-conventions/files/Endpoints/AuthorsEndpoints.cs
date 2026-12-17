using Microsoft.AspNetCore.Http.HttpResults;
using Shelf.Api.Contracts;
using Shelf.Api.Data;

namespace Shelf.Api.Endpoints;

public static class AuthorsEndpoints
{
    public static RouteGroupBuilder MapAuthorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/authors");

        group.MapGet("/", (ShelfStore store, int? page, int? pageSize, string? country) =>
        {
            if (Paging.Normalize(page, pageSize) is not var (p, s))
                return (Results<Ok<PagedResult<Author>>, ValidationProblem>)TypedResults.ValidationProblem(
                    new Dictionary<string, string[]> { ["pageSize"] = [$"page >= 1 and 1 <= pageSize <= {Paging.MaxPageSize}"] });
            var query = store.Authors.Values.AsEnumerable();
            if (country is not null) query = query.Where(a => a.Country == country);
            return TypedResults.Ok(Paging.Slice(query.OrderBy(a => a.Name), p, s));
        });

        group.MapGet("/{id:guid}", Results<Ok<Author>, NotFound> (ShelfStore store, Guid id) =>
            store.Authors.TryGetValue(id, out var a) ? TypedResults.Ok(a) : TypedResults.NotFound());

        group.MapPost("/", (ShelfStore store, CreateAuthorRequest req) =>
        {
            var author = new Author(Guid.NewGuid(), req.Name, req.Country, Retired: false);
            store.Authors[author.Id] = author;
            return TypedResults.Created($"/api/authors/{author.Id}", author);
        });

        group.MapPatch("/{id:guid}", Results<Ok<Author>, NotFound> (ShelfStore store, Guid id, UpdateAuthorRequest req) =>
        {
            if (!store.Authors.TryGetValue(id, out var a)) return TypedResults.NotFound();
            var updated = a with { Name = req.Name ?? a.Name, Country = req.Country ?? a.Country };
            store.Authors[id] = updated;
            return TypedResults.Ok(updated);
        });

        group.MapDelete("/{id:guid}", Results<NoContent, NotFound> (ShelfStore store, Guid id) =>
            store.Authors.TryRemove(id, out _) ? TypedResults.NoContent() : TypedResults.NotFound());

        // State changes are explicit actions, not fields set through PATCH.
        group.MapPost("/{id:guid}/retire", Results<Ok<Author>, NotFound> (ShelfStore store, Guid id) =>
        {
            if (!store.Authors.TryGetValue(id, out var a)) return TypedResults.NotFound();
            var retired = a with { Retired = true };
            store.Authors[id] = retired;
            return TypedResults.Ok(retired);
        });

        return group;
    }
}
