using Procurement.Host;
using Procurement.Purchasing;
using Procurement.Receiving;

namespace Procurement.Tests;

public sealed class ProcurementWorkflowTests
{
    [Fact]
    public void Repeating_same_purchase_request_returns_the_original_order_and_event()
    {
        var purchasing = new PurchasingModule();
        var request = OrderRequest("request-17");

        var first = purchasing.PlaceOrder(request);
        var replay = purchasing.PlaceOrder(OrderRequest("request-17"));

        Assert.Equal(first, replay);
        Assert.Single(purchasing.ReadPendingMessages());
    }

    [Fact]
    public void Reusing_request_key_with_changed_payload_is_rejected()
    {
        var purchasing = new PurchasingModule();
        purchasing.PlaceOrder(OrderRequest("request-17"));

        var changed = new PlacePurchaseOrder(
            "request-17", "Northwind Supply", [new PurchaseOrderLine("WIDGET-1", 13)]);

        Assert.Throws<ChangedRequestException>(() => purchasing.PlaceOrder(changed));
        Assert.Single(purchasing.ReadPendingMessages());
    }

    [Fact]
    public void Failed_delivery_keeps_outbox_work_pending_for_recovery()
    {
        var purchasing = new PurchasingModule();
        var receiving = new ReceivingModule();
        var coordinator = new ProcurementCoordinator(purchasing, receiving);
        var order = purchasing.PlaceOrder(OrderRequest("request-18"));

        Assert.Throws<IOException>(() => coordinator.DeliverPending(_ => false));
        Assert.Single(purchasing.ReadPendingMessages());
        Assert.Null(receiving.FindReceipt(order.PurchaseOrderId));

        var report = coordinator.DeliverPending();

        Assert.Equal(1, report.DeliveredCount);
        Assert.Empty(purchasing.ReadPendingMessages());
        Assert.NotNull(receiving.FindReceipt(order.PurchaseOrderId));
    }

    [Fact]
    public void Receiver_inbox_returns_existing_result_for_same_event_and_payload()
    {
        var receiving = new ReceivingModule();
        var purchasing = new PurchasingModule();
        purchasing.PlaceOrder(OrderRequest("request-19"));
        var message = ToReceive(Assert.Single(purchasing.ReadPendingMessages()).Event);

        var first = receiving.Receive(message);
        var replay = receiving.Receive(message);

        Assert.Equal(ReceiveStatus.Recorded, first.Status);
        Assert.Equal(ReceiveStatus.AlreadyRecorded, replay.Status);
        Assert.Equal(first.Receipt, replay.Receipt);
    }

    [Fact]
    public void Receiver_rejects_same_event_id_with_changed_payload()
    {
        var receiving = new ReceivingModule();
        var purchasing = new PurchasingModule();
        purchasing.PlaceOrder(OrderRequest("request-20"));
        var message = ToReceive(Assert.Single(purchasing.ReadPendingMessages()).Event);
        receiving.Receive(message);

        var changed = message with { Supplier = "Different Supplier" };

        Assert.Throws<ChangedMessageException>(() => receiving.Receive(changed));
    }

    [Fact]
    public void Crash_after_receiver_write_before_outbox_mark_replays_safely()
    {
        var purchasing = new PurchasingModule();
        var receiving = new ReceivingModule();
        var coordinator = new ProcurementCoordinator(purchasing, receiving);
        var order = purchasing.PlaceOrder(OrderRequest("request-21"));
        var pending = Assert.Single(purchasing.ReadPendingMessages());

        var firstReceive = receiving.Receive(ToReceive(pending.Event));
        Assert.Equal(ReceiveStatus.Recorded, firstReceive.Status);
        Assert.Single(purchasing.ReadPendingMessages());

        var recovery = coordinator.DeliverPending();

        Assert.Equal(1, recovery.DeliveredCount);
        Assert.Empty(purchasing.ReadPendingMessages());
        Assert.Equal(order.PurchaseOrderId, receiving.FindReceipt(order.PurchaseOrderId)?.PurchaseOrderId);
    }

    [Fact]
    public void New_event_for_existing_order_never_creates_a_false_success_on_retry()
    {
        var receiving = new ReceivingModule();
        var purchasing = new PurchasingModule();
        purchasing.PlaceOrder(OrderRequest("request-22"));
        var message = ToReceive(Assert.Single(purchasing.ReadPendingMessages()).Event);
        var first = receiving.Receive(message);
        var different = message with { EventId = Guid.NewGuid() };

        Assert.Throws<ChangedMessageException>(() => receiving.Receive(different));
        Assert.Throws<ChangedMessageException>(() => receiving.Receive(different));
        Assert.Equal(first.Receipt, receiving.FindReceipt(message.PurchaseOrderId));
    }

    [Fact]
    public void Concurrent_retries_create_one_order_and_one_receipt()
    {
        var purchasing = new PurchasingModule();
        var receiving = new ReceivingModule();
        var orders = Enumerable.Range(0, 12).AsParallel()
            .Select(_ => purchasing.PlaceOrder(OrderRequest("same"))).ToArray();
        Assert.Single(orders.Distinct());
        var message = ToReceive(Assert.Single(purchasing.ReadPendingMessages()).Event);
        var results = Enumerable.Range(0, 12).AsParallel()
            .Select(_ => receiving.Receive(message)).ToArray();
        Assert.Single(results, result => result.Status == ReceiveStatus.Recorded);
        Assert.Single(results.Select(result => result.Receipt).Distinct());
    }

    private static PlacePurchaseOrder OrderRequest(string requestKey) => new(
        requestKey,
        "Northwind Supply",
        [new PurchaseOrderLine("WIDGET-1", 12), new PurchaseOrderLine("BOLT-4", 80)]);

    private static ReceivePurchaseOrder ToReceive(PurchaseOrderPlaced message) => new(
        message.EventId,
        message.PurchaseOrderId,
        message.Version,
        message.Supplier,
        message.Lines.Select(line => new ReceiveOrderLine(line.Sku, line.Quantity)).ToArray(),
        message.OccurredAt);

}
