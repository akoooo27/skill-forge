public sealed class InvoiceRepository(BillingDbContext db) : IInvoiceRepository
{
    public Task<Invoice?> Get(Guid id, CancellationToken ct) =>
        db.Invoices.SingleOrDefaultAsync(x => x.Id == id, ct);
}
