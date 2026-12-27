using Depot.Inventory;
using Depot.Features.RegisterItem;

namespace Depot.Tests;

internal sealed class LegacyMonolithFixture : DepotBehaviorTests.IDepotScenario
{
    internal DepotState Inventory { get; } = new();
    private readonly HashSet<string> _orders = new(StringComparer.OrdinalIgnoreCase);

    public OperationResult Register(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return OperationResult.Rejected("invalid-sku");
        }

        return Inventory.TryCreateItem(sku.Trim())
            ? OperationResult.Success("item-registered")
            : OperationResult.Rejected("item-already-exists");
    }

    public OperationResult Receive(string sku, int quantity)
    {
        if (quantity <= 0)
        {
            return OperationResult.Rejected("invalid-quantity");
        }

        if (!Inventory.TryReceive(sku, quantity))
        {
            return OperationResult.Rejected("unknown-item");
        }

        return OperationResult.Success("stock-received");
    }

    public OperationResult Fulfill(string orderId, IReadOnlyList<OrderLine> lines)
    {
        if (string.IsNullOrWhiteSpace(orderId))
        {
            return OperationResult.Rejected("invalid-order-id");
        }

        if (lines.Count == 0 || lines.Any(line => line.Quantity <= 0))
        {
            return OperationResult.Rejected("invalid-order-lines");
        }

        if (_orders.Contains(orderId.Trim()))
        {
            return OperationResult.Rejected("order-already-fulfilled");
        }

        if (lines.Select(line => line.Sku).Distinct(StringComparer.OrdinalIgnoreCase).Count() != lines.Count)
        {
            return OperationResult.Rejected("duplicate-item-line");
        }

        var result = Inventory.TryCommitFulfillment(orderId, lines);
        if (result == FulfillmentCommit.UnknownItem) return OperationResult.Rejected("unknown-item");
        if (result != FulfillmentCommit.Committed) return OperationResult.Rejected("insufficient-stock");

        _orders.Add(orderId.Trim());
        return OperationResult.Success("order-fulfilled");
    }

    public int? Stock(string sku) => Inventory.AvailableStock(sku);
}

internal sealed class BridgeFixture : DepotBehaviorTests.IDepotScenario
{
    private readonly SharedAdminService _admin = new();
    private readonly RegisterItemHandler _register;
    private readonly ReceiveStockEndpoint _receive;
    private readonly FulfillOrderEndpoint _fulfill;

    public BridgeFixture()
    {
        _register = new RegisterItemHandler(_admin.Inventory);
        _receive = new ReceiveStockEndpoint(_admin);
        _fulfill = new FulfillOrderEndpoint(_admin);
    }

    public OperationResult Register(string sku) => _register.Handle(sku);

    public OperationResult Receive(string sku, int quantity) => _receive.Execute(sku, quantity);

    public OperationResult Fulfill(string orderId, IReadOnlyList<OrderLine> lines) => _fulfill.Execute(orderId, lines);

    public int? Stock(string sku) => _admin.Stock(sku);

    private sealed class ReceiveStockEndpoint(SharedAdminService admin)
    {
        public OperationResult Execute(string sku, int quantity) => admin.Receive(sku, quantity);
    }

    private sealed class FulfillOrderEndpoint(SharedAdminService admin)
    {
        public OperationResult Execute(string orderId, IReadOnlyList<OrderLine> lines) => admin.Fulfill(orderId, lines);
    }

    private sealed class SharedAdminService
    {
        private readonly LegacyMonolithFixture _monolith = new();

        public DepotState Inventory => _monolith.Inventory;

        public OperationResult Receive(string sku, int quantity) => _monolith.Receive(sku, quantity);

        public OperationResult Fulfill(string orderId, IReadOnlyList<OrderLine> lines) => _monolith.Fulfill(orderId, lines);

        public int? Stock(string sku) => _monolith.Stock(sku);
    }
}
