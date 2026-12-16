using Pricing;

namespace Pricing.Tests;

public class PricingTests
{
    private static PriceList Prices()
    {
        var p = new PriceList();
        p.Set("mug", 8.50m, "usd");
        p.Set("tee", 19.99m, "USD");
        return p;
    }

    [Fact]
    public void Price_list_normalizes_currency_codes()
    {
        Assert.Equal((8.50m, "USD"), Prices().PriceOf("MUG"));
    }

    [Fact]
    public void Checkout_totals_the_basket()
    {
        var checkout = new CheckoutService(Prices());
        Assert.Equal((56.98m, "USD"), checkout.Price(new Dictionary<string, int> { ["mug"] = 2, ["tee"] = 2 }));
    }

    [Fact]
    public void Invoice_total_rounds_to_cents()
    {
        Assert.Equal((0.67m, "USD"), InvoiceTotals.Total(new[] { (0.3333m, "USD", 2) }));
    }

    [Fact]
    public void Unknown_sku_throws()
    {
        Assert.Throws<KeyNotFoundException>(() => Prices().PriceOf("hat"));
    }
}
