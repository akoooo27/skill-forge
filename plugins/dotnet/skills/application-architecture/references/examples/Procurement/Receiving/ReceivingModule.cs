using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Procurement.Receiving;

public enum ReceiveStatus
{
    Recorded,
    AlreadyRecorded
}

public sealed record ReceiptSummary(Guid PurchaseOrderId, string Supplier, int LineCount, DateTimeOffset ReceivedAt);

public sealed record ReceiveOrderLine(string Sku, int Quantity);

public sealed record ReceivePurchaseOrder(
    Guid EventId,
    Guid PurchaseOrderId,
    int Version,
    string Supplier,
    IReadOnlyList<ReceiveOrderLine> Lines,
    DateTimeOffset OccurredAt);

public sealed record ReceiveResult(ReceiveStatus Status, ReceiptSummary Receipt);

public sealed class ChangedMessageException(string message) : InvalidOperationException(message);

public sealed class ReceivingModule
{
    private readonly Lock gate = new();
    private readonly ReceivingStore _store = new();

    public ReceiveResult Receive(ReceivePurchaseOrder message)
    {
        lock (gate)
        {
            ArgumentNullException.ThrowIfNull(message);
            Validate(message);

            var fingerprint = Fingerprint(message);
            if (_store.Inbox.TryGetValue(message.EventId, out var existing))
            {
                if (existing.Fingerprint != fingerprint)
                {
                    throw new ChangedMessageException("An event ID cannot be replayed with changed order details.");
                }

                return new ReceiveResult(ReceiveStatus.AlreadyRecorded, existing.Receipt);
            }

            // A different event cannot replace an order already received.
            // Reject before inserting an inbox row that a retry could mistake for success.
            if (_store.Receipts.ContainsKey(message.PurchaseOrderId))
                throw new ChangedMessageException("Order already received under another event.");

            var receipt = new ReceiptSummary(
                message.PurchaseOrderId, message.Supplier, message.Lines.Count, DateTimeOffset.UtcNow);

            // One module-owned write records the inbox identity and receipt together.
            _store.Inbox.Add(message.EventId, new InboxRecord(fingerprint, receipt));
            _store.Receipts.Add(message.PurchaseOrderId, receipt);
            return new ReceiveResult(ReceiveStatus.Recorded, receipt);
        }
    }

    public ReceiptSummary? FindReceipt(Guid purchaseOrderId)
    {
        lock (gate) return _store.Receipts.GetValueOrDefault(purchaseOrderId);
    }

    private static void Validate(ReceivePurchaseOrder message)
    {
        if (message.EventId == Guid.Empty || message.PurchaseOrderId == Guid.Empty || message.Version != 1)
        {
            throw new ArgumentException("The message identity and version must be valid.", nameof(message));
        }

        if (string.IsNullOrWhiteSpace(message.Supplier) || message.Lines is null || message.Lines.Count == 0)
        {
            throw new ArgumentException("The message must contain a supplier and order lines.", nameof(message));
        }

        if (message.Lines.Any(line => string.IsNullOrWhiteSpace(line.Sku) || line.Quantity <= 0))
        {
            throw new ArgumentException("Each line requires a SKU and a positive quantity.", nameof(message));
        }
    }

    private static string Fingerprint(ReceivePurchaseOrder message)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
        {
            message.PurchaseOrderId,
            message.Version,
            message.Supplier,
            message.Lines
        }));
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    private sealed record InboxRecord(string Fingerprint, ReceiptSummary Receipt);

    private sealed class ReceivingStore
    {
        internal Dictionary<Guid, InboxRecord> Inbox { get; } = [];
        internal Dictionary<Guid, ReceiptSummary> Receipts { get; } = [];
    }
}
