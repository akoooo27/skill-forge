using Grpc.Core;
using Inventory.V1;

namespace Inventory.Api.Services;

public sealed class InventoryService : V1.InventoryService.InventoryServiceBase
{
    private static readonly List<Item> Items =
    [
        new() { Name = "items/sku-1042", Sku = "sku-1042", DisplayName = "Pallet wrap", Quantity = 340, WarehouseCode = "BER-1", ReorderLevel = 50 },
    ];

    public override Task<Item> GetItem(GetItemRequest request, ServerCallContext context) =>
        Task.FromResult(Items.FirstOrDefault(i => i.Name == request.Name)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"{request.Name} not found")));

    public override Task<ListItemsResponse> ListItems(ListItemsRequest request, ServerCallContext context)
    {
        var response = new ListItemsResponse();
        response.Items.AddRange(Items);
        return Task.FromResult(response);
    }

    public override Task<Item> UpdateItem(UpdateItemRequest request, ServerCallContext context)
    {
        var item = Items.FirstOrDefault(i => i.Name == request.Item.Name)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"{request.Item.Name} not found"));
        request.UpdateMask.Merge(request.Item, item);
        return Task.FromResult(item);
    }
}
