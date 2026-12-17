using System.Collections.Concurrent;
using Catalog.Api.Contracts;

namespace Catalog.Api.Data;

public sealed class CatalogStore
{
    public ConcurrentDictionary<string, Product> Products { get; } = new();

    // requestId -> product created for that request (entries kept for 10 minutes in production).
    public ConcurrentDictionary<string, Product> CreatedByRequestId { get; } = new();
}
