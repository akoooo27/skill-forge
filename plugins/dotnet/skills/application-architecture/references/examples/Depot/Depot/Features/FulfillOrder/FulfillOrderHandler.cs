using Depot.Inventory;

namespace Depot.Features.FulfillOrder;

public sealed class FulfillOrderHandler(DepotState state)
{
    public OperationResult Handle(string orderId, IReadOnlyList<OrderLine> lines)
    {
        return state.TryCommitFulfillment(orderId, lines) switch
        {
            FulfillmentCommit.InvalidOrder => OperationResult.Rejected("invalid-order-id"),
            FulfillmentCommit.InvalidLines => OperationResult.Rejected("invalid-order-lines"),
            FulfillmentCommit.DuplicateItem => OperationResult.Rejected("duplicate-item-line"),
            FulfillmentCommit.Committed => OperationResult.Success("order-fulfilled"),
            FulfillmentCommit.OrderAlreadyFulfilled => OperationResult.Rejected("order-already-fulfilled"),
            FulfillmentCommit.UnknownItem => OperationResult.Rejected("unknown-item"),
            FulfillmentCommit.InsufficientStock => OperationResult.Rejected("insufficient-stock"),
            _ => throw new InvalidOperationException("Unexpected fulfillment commit result.")
        };
    }
}
