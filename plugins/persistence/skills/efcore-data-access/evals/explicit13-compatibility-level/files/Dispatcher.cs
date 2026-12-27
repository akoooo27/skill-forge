using Microsoft.EntityFrameworkCore;

namespace Routing;

public sealed class Route
{
    public long Id { get; set; }
    public Guid TenantId { get; set; }
    public int RouteNumber { get; set; }
    public bool Enabled { get; set; }
}

public sealed class RoutingDb(DbContextOptions<RoutingDb> options) : DbContext(options)
{
    public DbSet<Route> Routes => Set<Route>();
}

public static class RoutingSetup
{
    public static RoutingDb Connect(string connectionString)
    {
        var options = new DbContextOptionsBuilder<RoutingDb>().UseSqlServer(connectionString).Options;
        return new RoutingDb(options);
    }
}

public sealed class Dispatcher(RoutingDb db)
{
    public Task<List<long>> Resolve(
        Guid tenantId, int[] routeNumbers, CancellationToken cancellationToken) =>
        db.Routes.Where(r => r.TenantId == tenantId && r.Enabled
            && routeNumbers.Contains(r.RouteNumber))
            .Select(r => r.Id).ToListAsync(cancellationToken);
}
