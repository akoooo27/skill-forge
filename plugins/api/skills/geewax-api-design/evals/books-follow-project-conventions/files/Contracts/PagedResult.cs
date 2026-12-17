namespace Shelf.Api.Contracts;

// Every list endpoint in this API returns this shape. page is 1-based; pageSize defaults to 20, max 100.
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, bool HasMore);

public static class Paging
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static (int Page, int PageSize)? Normalize(int? page, int? pageSize)
    {
        var p = page ?? 1;
        var s = pageSize ?? DefaultPageSize;
        if (p < 1 || s < 1 || s > MaxPageSize) return null;
        return (p, s);
    }

    public static PagedResult<T> Slice<T>(IEnumerable<T> source, int page, int pageSize)
    {
        var items = source.Skip((page - 1) * pageSize).Take(pageSize + 1).ToList();
        var hasMore = items.Count > pageSize;
        return new PagedResult<T>(items.Take(pageSize).ToList(), page, pageSize, hasMore);
    }
}
