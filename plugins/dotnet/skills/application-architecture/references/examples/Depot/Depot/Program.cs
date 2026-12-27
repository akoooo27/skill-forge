using Depot.Features.FulfillOrder;
using Depot.Features.ReceiveStock;
using Depot.Features.RegisterItem;
using Depot.Inventory;

var state = new DepotState();
var register = new RegisterItemHandler(state);
var receive = new ReceiveStockHandler(state);
var fulfill = new FulfillOrderHandler(state);

Console.WriteLine("Depot admin demo");
Print("Register SKU A-100", register.Handle("A-100"));
Print("Receive 8 units", receive.Handle("A-100", 8));
Print("Fulfill order O-7", fulfill.Handle("O-7", [new OrderLine("A-100", 3)]));
Console.WriteLine($"Available A-100: {state.AvailableStock("A-100")}");

static void Print(string action, OperationResult result) =>
    Console.WriteLine($"{action}: {result.Code}");

public sealed record OperationResult(bool Succeeded, string Code)
{
    public static OperationResult Success(string code) => new(true, code);

    public static OperationResult Rejected(string code) => new(false, code);
}
