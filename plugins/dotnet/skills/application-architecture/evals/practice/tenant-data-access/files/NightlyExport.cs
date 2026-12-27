public sealed class NightlyExport(ReportService reports)
{
    public async Task Run(Guid tenantId, CancellationToken ct)
    {
        var rows = await reports.ExportAll(tenantId);
        await WriteCsv(rows, ct);
    }
}
