using Microsoft.EntityFrameworkCore;

namespace Quarry.Dispatch;

public enum RouteState { Ready, Delayed, Blocked, Closed }

public sealed class Route
{
    public long Id { get; set; }
    public int DepotId { get; set; }
    public string DisplayCode { get; set; } = "";
}

public sealed class RouteEvent
{
    public long Id { get; set; }
    public long RouteId { get; set; }
    public DateTime OccurredUtc { get; set; }
    public RouteState State { get; set; }
}

public sealed class DispatchDb(DbContextOptions<DispatchDb> options) : DbContext(options)
{
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<RouteEvent> RouteEvents => Set<RouteEvent>();
}

public sealed record FeedCursor(DateTime OccurredUtc, long EventId);
public sealed record FeedItem(long RouteId, string Code, DateTime OccurredUtc, long EventId, RouteState State);

public sealed class RouteFeed(DispatchDb db)
{
    public async Task<IReadOnlyList<FeedItem>> ReadAsync(int depotId, FeedCursor? after, CancellationToken ct)
    {
        var rows = await (
            from route in db.Routes.AsNoTracking()
            join routeEvent in db.RouteEvents.AsNoTracking() on route.Id equals routeEvent.RouteId
            where route.DepotId == depotId
            select new FeedItem(route.Id, route.DisplayCode, routeEvent.OccurredUtc,
                routeEvent.Id, routeEvent.State)).ToListAsync(ct);

        return rows.GroupBy(x => x.RouteId)
            .Select(g => g.OrderByDescending(x => x.OccurredUtc).ThenByDescending(x => x.EventId).First())
            .Where(x => NeedsAttention(x.State))
            .Where(x => after is null || x.OccurredUtc < after.OccurredUtc ||
                (x.OccurredUtc == after.OccurredUtc && x.EventId < after.EventId))
            .OrderByDescending(x => x.OccurredUtc)
            .ThenByDescending(x => x.EventId)
            .Take(100).ToArray();
    }

    private static bool NeedsAttention(RouteState state) =>
        state is RouteState.Delayed or RouteState.Blocked;
}
