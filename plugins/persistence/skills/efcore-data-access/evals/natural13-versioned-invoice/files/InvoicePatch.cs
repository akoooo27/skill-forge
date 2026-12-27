using Microsoft.EntityFrameworkCore;

namespace Invoicing;

public sealed class Invoice
{
    public long Id { get; set; }
    public string Status { get; set; } = "Draft";
    public string Memo { get; set; } = "";
    public byte[] Version { get; set; } = [];
}

public sealed class InvoiceDb(DbContextOptions<InvoiceDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder model) =>
        model.Entity<Invoice>().Property(invoice => invoice.Version).IsRowVersion();
}

public sealed class InvoicePatch(InvoiceDb db)
{
    public async Task<int> SetMemo(
        long id, string memo, byte[] ifMatch, CancellationToken cancellationToken)
    {
        var invoice = await db.Invoices.SingleOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (invoice is null)
            return 404;

        var entry = db.Entry(invoice);
        entry.Property(i => i.Version).OriginalValue = ifMatch;
        invoice.Memo = memo;
        entry.Property(i => i.Memo).IsModified = true;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return 204;
        }
        catch (DbUpdateConcurrencyException)
        {
            return 412;
        }
    }
}
