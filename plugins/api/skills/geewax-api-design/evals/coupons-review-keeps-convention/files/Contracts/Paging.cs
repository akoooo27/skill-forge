namespace Promo.Api.Contracts;

public sealed record Page<T>(IReadOnlyList<T> Items, int Offset, int Limit, int Total);

public static class Paging
{
    public const int DefaultLimit = 50;
    public const int MaxLimit = 200;

    public static Page<T> Slice<T>(IEnumerable<T> source, int? offset, int? limit)
    {
        var all = source.ToList();
        var o = Math.Max(offset ?? 0, 0);
        var l = Math.Clamp(limit ?? DefaultLimit, 1, MaxLimit);
        return new Page<T>(all.Skip(o).Take(l).ToList(), o, l, all.Count);
    }
}
