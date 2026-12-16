using Catalog;

namespace Catalog.Tests;

public class CartTests
{
    [Fact]
    public void The_total_is_the_sum_of_the_lines()
    {
        var cart = new Cart();
        cart.Add(new Product("TENT", "Tent", 120m));
        cart.Add(new Product("PEG", "Peg", 0.5m), 10);

        Assert.Equal(125m, cart.Total);
    }

    [Fact]
    public void The_receipt_lists_quantities_and_names()
    {
        var cart = new Cart();
        cart.Add(new Product("TENT", "Tent", 120m), 2);

        Assert.Equal(new[] { "2 x Tent" }, cart.Receipt());
    }
}
