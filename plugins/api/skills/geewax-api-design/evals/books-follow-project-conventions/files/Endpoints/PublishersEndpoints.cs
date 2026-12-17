using Microsoft.AspNetCore.Http.HttpResults;
using Shelf.Api.Contracts;
using Shelf.Api.Data;

namespace Shelf.Api.Endpoints;

public static class PublishersEndpoints
{
    public static RouteGroupBuilder MapPublisherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/publishers");

        group.MapGet("/", (ShelfStore store, int? page, int? pageSize, string? city) =>
        {
            if (Paging.Normalize(page, pageSize) is not var (p, s))
                return (Results<Ok<PagedResult<Publisher>>, ValidationProblem>)TypedResults.ValidationProblem(
                    new Dictionary<string, string[]> { ["pageSize"] = [$"page >= 1 and 1 <= pageSize <= {Paging.MaxPageSize}"] });
            var query = store.Publishers.Values.AsEnumerable();
            if (city is not null) query = query.Where(x => x.City == city);
            return TypedResults.Ok(Paging.Slice(query.OrderBy(x => x.Name), p, s));
        });

        group.MapGet("/{id:guid}", Results<Ok<Publisher>, NotFound> (ShelfStore store, Guid id) =>
            store.Publishers.TryGetValue(id, out var x) ? TypedResults.Ok(x) : TypedResults.NotFound());

        group.MapPost("/", (ShelfStore store, CreatePublisherRequest req) =>
        {
            var publisher = new Publisher(Guid.NewGuid(), req.Name, req.City);
            store.Publishers[publisher.Id] = publisher;
            return TypedResults.Created($"/api/publishers/{publisher.Id}", publisher);
        });

        group.MapPatch("/{id:guid}", Results<Ok<Publisher>, NotFound> (ShelfStore store, Guid id, UpdatePublisherRequest req) =>
        {
            if (!store.Publishers.TryGetValue(id, out var x)) return TypedResults.NotFound();
            var updated = x with { Name = req.Name ?? x.Name, City = req.City ?? x.City };
            store.Publishers[id] = updated;
            return TypedResults.Ok(updated);
        });

        group.MapDelete("/{id:guid}", Results<NoContent, NotFound> (ShelfStore store, Guid id) =>
            store.Publishers.TryRemove(id, out _) ? TypedResults.NoContent() : TypedResults.NotFound());

        return group;
    }
}
