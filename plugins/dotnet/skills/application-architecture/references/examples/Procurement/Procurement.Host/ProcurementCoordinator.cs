using Procurement.Purchasing;
using Procurement.Receiving;

namespace Procurement.Host;

public sealed record DeliveryReport(int DeliveredCount);

public sealed class ProcurementCoordinator(PurchasingModule purchasing, ReceivingModule receiving)
{
    public DeliveryReport DeliverPending(Func<OutboxMessage, bool>? transportAvailable = null)
    {
        transportAvailable ??= static _ => true;
        var delivered = 0;

        foreach (var message in purchasing.ReadPendingMessages())
        {
            if (!transportAvailable(message))
            {
                throw new IOException($"Delivery of message {message.Id} failed. It remains pending in Purchasing.");
            }

            var source = message.Event;
            receiving.Receive(new ReceivePurchaseOrder(
                source.EventId,
                source.PurchaseOrderId,
                source.Version,
                source.Supplier,
                source.Lines.Select(line => new ReceiveOrderLine(line.Sku, line.Quantity)).ToArray(),
                source.OccurredAt));

            // A crash after Receive and before this mark causes a safe inbox replay.
            purchasing.MarkMessagePublished(message.Id);
            delivered++;
        }

        return new DeliveryReport(delivered);
    }
}
