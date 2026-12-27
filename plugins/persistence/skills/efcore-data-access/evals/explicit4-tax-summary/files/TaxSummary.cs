public record TaxRow(long InvoiceId, decimal Vat);
public async Task<List<TaxRow>> Get(BillingDb db, int tenantId, DateTime fromUtc,
    DateTime toUtc, long afterInvoiceId, CancellationToken ct) {
    return await db.Lines.AsNoTracking()
        .Where(l => l.TenantId == tenantId && l.BookedAt >= fromUtc && l.BookedAt < toUtc
            && !l.IsVoid && l.InvoiceId > afterInvoiceId)
        .Select(l => new { l.InvoiceId,
            LineVat = Math.Round(l.Net * l.TaxRate, 2, MidpointRounding.AwayFromZero) })
        .GroupBy(l => l.InvoiceId)
        .OrderBy(g => g.Key).Take(100)
        .Select(g => new TaxRow(g.Key, g.Sum(l => l.LineVat)))
        .ToListAsync(ct);
}
// BillingDb model:
// Lines.Net: decimal, HasPrecision(18,4), PostgreSQL numeric(18,4)
// Lines.TaxRate: decimal, HasPrecision(12,8), PostgreSQL numeric(12,8)
// Lines.BookedAt: DateTime UTC, PostgreSQL timestamptz
// Lines.InvoiceId: long; Lines.IsVoid: bool; Lines.TenantId: int
