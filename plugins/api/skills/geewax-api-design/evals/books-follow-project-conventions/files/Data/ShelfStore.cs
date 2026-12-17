using System.Collections.Concurrent;
using Shelf.Api.Contracts;

namespace Shelf.Api.Data;

public sealed class ShelfStore
{
    public ConcurrentDictionary<Guid, Author> Authors { get; } = new();
    public ConcurrentDictionary<Guid, Publisher> Publishers { get; } = new();
}
