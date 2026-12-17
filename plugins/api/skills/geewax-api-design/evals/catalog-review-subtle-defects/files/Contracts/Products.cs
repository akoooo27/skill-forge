namespace Catalog.Api.Contracts;

public sealed record Product(string Id, string Title, decimal Price, string Currency, string Status, DateTimeOffset CreateTime);

public sealed record CreateProductRequest(string RequestId, string Title, decimal Price, string Currency);

public sealed record ListProductsResponse(IReadOnlyList<Product> Items, int NextOffset);
