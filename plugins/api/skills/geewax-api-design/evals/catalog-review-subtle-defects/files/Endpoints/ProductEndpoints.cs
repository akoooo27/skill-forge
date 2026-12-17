using Catalog.Api.Contracts;
using Catalog.Api.Data;

namespace Catalog.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/v1/products");

        products.MapGet("/", (CatalogStore store, int? pageSize, int? offset, string? filter) =>
        {
            var size = Math.Clamp(pageSize ?? 50, 1, 200);
            var start = Math.Max(offset ?? 0, 0);
            var matching = store.Products.Values
                .Where(p => Filters.Matches(p, filter))
                .OrderBy(p => p.CreateTime)
                .Skip(start)
                .Take(size)
                .ToList();
            return Results.Ok(new ListProductsResponse(matching, start + matching.Count));
        });

        products.MapGet("/{productId}", (string productId, CatalogStore store) =>
            store.Products.TryGetValue(productId, out var p) ? Results.Ok(p) : Results.NotFound());

        products.MapPost("/", (CreateProductRequest r, CatalogStore store) =>
        {
            if (store.CreatedByRequestId.TryGetValue(r.RequestId, out var earlier))
                return Results.Ok(earlier);

            var p = new Product("prd_" + Guid.NewGuid().ToString("N")[..12], r.Title, r.Price, r.Currency, "draft", DateTimeOffset.UtcNow);
            store.Products[p.Id] = p;
            store.CreatedByRequestId[r.RequestId] = p;
            return Results.Created($"/v1/products/{p.Id}", p);
        });

        products.MapGet("/{productId}:publish", (string productId, CatalogStore store) =>
        {
            if (!store.Products.TryGetValue(productId, out var p)) return Results.NotFound();
            store.Products[productId] = p = p with { Status = "published" };
            return Results.Ok(p);
        });

        products.MapPost("/{productId}:archive", (string productId, CatalogStore store) =>
        {
            if (!store.Products.TryGetValue(productId, out var p)) return Results.NotFound();
            store.Products[productId] = p = p with { Status = "archived" };
            return Results.Ok(p);
        });

        products.MapDelete("/{productId}", (string productId, CatalogStore store) =>
            store.Products.TryRemove(productId, out _) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}

internal static class Filters
{
    // Filter expressions are evaluated per product; only status equality is supported in this sample.
    public static bool Matches(Product p, string? filter) =>
        string.IsNullOrWhiteSpace(filter)
        || !filter.StartsWith("status = ", StringComparison.Ordinal)
        || filter["status = ".Length..].Trim('"') == p.Status;
}
