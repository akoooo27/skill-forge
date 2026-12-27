public sealed class ReportService(AppDb db)
{
    public Task<List<Invoice>> Get(Guid tenantId) => db.Invoices
        .Where(x => x.TenantId == tenantId && x.State != "Deleted")
        .OrderByDescending(x => x.CreatedAt).Take(500).ToListAsync();

    public Task<List<Invoice>> ExportAll(Guid tenantId) => db.Invoices
        .Where(x => x.TenantId == tenantId).ToListAsync();
}
