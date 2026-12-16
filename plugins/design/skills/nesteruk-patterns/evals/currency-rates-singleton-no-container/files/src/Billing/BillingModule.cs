namespace Billing;

/// <summary>
/// Wires up the billing services. The web host creates one BillingModule at startup and calls the
/// Create methods for every request; the nightly batch creates one per run.
/// </summary>
public sealed class BillingModule
{
    public InvoiceService CreateInvoiceService() => new();

    public QuoteService CreateQuoteService() => new();
}
