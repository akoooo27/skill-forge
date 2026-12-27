using Depot.Inventory;

namespace Depot.Features.RegisterItem;

public sealed class RegisterItemHandler(DepotState state)
{
    public OperationResult Handle(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return OperationResult.Rejected("invalid-sku");
        }

        return state.TryCreateItem(sku.Trim())
            ? OperationResult.Success("item-registered")
            : OperationResult.Rejected("item-already-exists");
    }
}
