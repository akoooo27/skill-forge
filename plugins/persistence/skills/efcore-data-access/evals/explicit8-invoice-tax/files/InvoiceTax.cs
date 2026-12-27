using Microsoft.EntityFrameworkCore;

public sealed class InvoiceTax(TaxDb db)
{
    public async Task<decimal> Existing(Guid tenant, long number, CancellationToken ct)
    {
        var lineTax = await db.TaxLines
            .Where(l => l.TenantId == tenant && l.InvoiceNo == number)
            .Select(l => l.UnroundedTax).ToListAsync(ct);
        return lineTax.Sum(tax => decimal.Round(tax, 2));
    }

    public Task<decimal> Proposed(Guid tenant, long number, CancellationToken ct) =>
        db.TaxLines.Where(l => l.TenantId == tenant && l.InvoiceNo == number)
            .SumAsync(l => Math.Round(l.UnroundedTax, 2), ct);
}
