namespace Catalog;

public sealed class Cart
{
    private readonly List<(Product Product, int Quantity)> _lines = new();

    public void Add(Product product, int quantity = 1) => _lines.Add((product, quantity));

    public decimal Total => _lines.Sum(l => l.Product.Price * l.Quantity);

    public IEnumerable<string> Receipt() =>
        _lines.Select(l => $"{l.Quantity} x {l.Product.Name}");
}
