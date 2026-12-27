namespace Depot.Inventory;

public sealed record OrderLine(string Sku, int Quantity);

public sealed class DepotState
{
    private readonly Dictionary<string, int> _stock = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _fulfilledOrders = new(StringComparer.OrdinalIgnoreCase);

    public bool TryCreateItem(string sku)
    {
        return !string.IsNullOrWhiteSpace(sku) && _stock.TryAdd(sku.Trim(), 0);
    }

    public bool TryReceive(string sku, int quantity)
    {
        if (quantity <= 0 || !_stock.TryGetValue(sku, out var current))
        {
            return false;
        }

        _stock[sku] = checked(current + quantity);
        return true;
    }

    public FulfillmentCommit TryCommitFulfillment(string orderId, IReadOnlyList<OrderLine> lines)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return FulfillmentCommit.InvalidOrder;
        if (lines.Count == 0 || lines.Any(line => line.Quantity <= 0))
            return FulfillmentCommit.InvalidLines;
        if (_fulfilledOrders.Contains(orderId.Trim()))
        {
            return FulfillmentCommit.OrderAlreadyFulfilled;
        }

        if (lines.Select(line => line.Sku).Distinct(StringComparer.OrdinalIgnoreCase).Count() != lines.Count)
            return FulfillmentCommit.DuplicateItem;

        foreach (var line in lines)
        {
            if (!_stock.TryGetValue(line.Sku, out var current))
            {
                return FulfillmentCommit.UnknownItem;
            }

            if (line.Quantity > current)
            {
                return FulfillmentCommit.InsufficientStock;
            }
        }

        foreach (var line in lines)
        {
            _stock[line.Sku] -= line.Quantity;
        }

        _fulfilledOrders.Add(orderId.Trim());
        return FulfillmentCommit.Committed;
    }

    public int? AvailableStock(string sku) => _stock.TryGetValue(sku, out var current) ? current : null;
}

public enum FulfillmentCommit
{
    Committed,
    InvalidOrder,
    InvalidLines,
    DuplicateItem,
    OrderAlreadyFulfilled,
    UnknownItem,
    InsufficientStock
}
