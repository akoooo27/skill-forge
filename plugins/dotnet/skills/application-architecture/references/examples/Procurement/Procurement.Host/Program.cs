using Procurement.Purchasing;
using Procurement.Receiving;

namespace Procurement.Host;

internal static class Program
{
    private static void Main()
    {
        var purchasing = new PurchasingModule();
        var receiving = new ReceivingModule();
        var coordinator = new ProcurementCoordinator(purchasing, receiving);

        var order = purchasing.PlaceOrder(new PlacePurchaseOrder(
            "demo-request-001",
            "Northwind Supply",
            [new PurchaseOrderLine("WIDGET-1", 12), new PurchaseOrderLine("BOLT-4", 80)]));

        var report = coordinator.DeliverPending();
        var receipt = receiving.FindReceipt(order.PurchaseOrderId);
        Console.WriteLine($"Purchase order {order.PurchaseOrderId} placed with {order.Supplier}.");
        Console.WriteLine($"Delivered {report.DeliveredCount} message(s); receiving recorded {receipt?.LineCount} lines.");
    }
}
