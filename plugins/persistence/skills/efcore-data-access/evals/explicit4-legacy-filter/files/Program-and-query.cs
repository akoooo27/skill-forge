// Previous release used Microsoft.EntityFrameworkCore.SqlServer 7.0.20.
services.AddDbContext<WarehouseDb>(o => o.UseSqlServer(configuration.GetConnectionString("Warehouse")));

public record OrderRow(long Id, int DepotId, DateTime CreatedAt);
public async Task<List<OrderRow>> Search(WarehouseDb db, int tenantId, int[] depotIds,
    long afterId, CancellationToken ct) {
    // Request validation: depotIds distinct, between 1 and 60 elements, positive integers;
    // tenantId comes from auth; afterId >= 0. Depot access has already been authorized.
    return await db.Orders.AsNoTracking()
        .Where(o => o.TenantId == tenantId && depotIds.Contains(o.DepotId) && o.Id > afterId)
        .OrderBy(o => o.Id)
        .Select(o => new OrderRow(o.Id, o.DepotId, o.CreatedAt))
        .Take(101).ToListAsync(ct);
}
