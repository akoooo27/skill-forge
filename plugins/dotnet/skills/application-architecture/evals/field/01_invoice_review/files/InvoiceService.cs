public sealed class InvoiceService(
    IInvoiceRepository invoices, ICardGateway cards,
    IEventBus events, BillingDbContext db)
{
    public async Task<Receipt?> Pay(Guid id, CancellationToken ct)
    {
        var invoice = await invoices.Get(id, ct);
        if (invoice is null || invoice.PaidAt is not null) return null;
        var charge = await cards.Charge(invoice.CustomerId, invoice.Total, ct);
        invoice.MarkPaid(charge.Reference, DateTimeOffset.UtcNow);
        await events.Publish(new InvoicePaid(invoice.Id, charge.Reference), ct);
        await db.SaveChangesAsync(ct);
        return new Receipt(invoice.Id, charge.Reference);
    }
}
