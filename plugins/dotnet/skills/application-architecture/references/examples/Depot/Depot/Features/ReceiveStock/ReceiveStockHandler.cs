using Depot.Inventory;

namespace Depot.Features.ReceiveStock;

public sealed class ReceiveStockHandler(DepotState state)
{
    public OperationResult Handle(string sku, int quantity)
    {
        if (quantity <= 0)
        {
            return OperationResult.Rejected("invalid-quantity");
        }

        return state.TryReceive(sku, quantity)
            ? OperationResult.Success("stock-received")
            : OperationResult.Rejected("unknown-item");
    }
}
