using Billing;

namespace Billing.Tests;

public class BillingTests
{
    private readonly BillingModule _module = new();

    [Fact]
    public void Invoice_total_converts_each_line()
    {
        decimal total = _module.CreateInvoiceService().TotalIn("USD", new[] { (92m, "EUR"), (10m, "USD") });
        Assert.Equal(110.00m, total);
    }

    [Fact]
    public void Quote_adds_margin_then_converts()
    {
        decimal quote = _module.CreateQuoteService().Quote(100m, "GBP", 10m);
        Assert.Equal(86.90m, quote);
    }

    [Fact]
    public void Unknown_currency_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => _module.CreateQuoteService().Quote(1m, "XYZ", 0m));
    }
}
