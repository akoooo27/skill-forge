using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Procurement.Purchasing;

public sealed record PurchaseOrderLine(string Sku, int Quantity);

public sealed record PlacePurchaseOrder(
    string RequestKey,
    string Supplier,
    IReadOnlyList<PurchaseOrderLine> Lines);

public sealed record PurchaseOrderSummary(Guid PurchaseOrderId, string Supplier, int LineCount);

public sealed record PurchaseOrderPlaced(
    Guid EventId,
    Guid PurchaseOrderId,
    int Version,
    string Supplier,
    IReadOnlyList<PurchaseOrderLine> Lines,
    DateTimeOffset OccurredAt);

public sealed record OutboxMessage(Guid Id, PurchaseOrderPlaced Event);

public sealed class ChangedRequestException(string message) : InvalidOperationException(message);

public sealed class PurchasingModule
{
    private readonly Lock gate = new();
    private readonly PurchasingStore _store = new();

    public PurchaseOrderSummary PlaceOrder(PlacePurchaseOrder request)
    {
        lock (gate)
        {
            ArgumentNullException.ThrowIfNull(request);
            Validate(request);

            var requestFingerprint = Fingerprint(request.Supplier, request.Lines);
            if (_store.Requests.TryGetValue(request.RequestKey, out var previous))
            {
                if (previous.Fingerprint != requestFingerprint)
                {
                    throw new ChangedRequestException("A request key cannot be reused with different order details.");
                }

                return previous.Summary;
            }

            var lines = Array.AsReadOnly(request.Lines.ToArray());
            var purchaseOrderId = Guid.NewGuid();
            var summary = new PurchaseOrderSummary(purchaseOrderId, request.Supplier, lines.Count);
            var placed = new PurchaseOrderPlaced(
                Guid.NewGuid(), purchaseOrderId, 1, request.Supplier, lines, DateTimeOffset.UtcNow);

            // One module-owned write records the order, request key, and its pending integration event.
            _store.Orders.Add(purchaseOrderId, summary);
            _store.Requests.Add(request.RequestKey, new RequestRecord(requestFingerprint, summary));
            _store.Outbox.Add(placed.EventId, placed);
            return summary;
        }
    }

    public IReadOnlyList<OutboxMessage> ReadPendingMessages()
    {
        lock (gate) return _store.Outbox.Values
            .Where(message => !_store.Published.Contains(message.EventId))
            .OrderBy(message => message.OccurredAt)
            .Select(message => new OutboxMessage(message.EventId, message))
            .ToArray();
    }

    public void MarkMessagePublished(Guid messageId)
    {
        lock (gate)
        {
            if (!_store.Outbox.ContainsKey(messageId))
            {
                throw new InvalidOperationException("The outbox message does not belong to Purchasing.");
            }

            _store.Published.Add(messageId);
        }
    }

    private static void Validate(PlacePurchaseOrder request)
    {
        if (string.IsNullOrWhiteSpace(request.RequestKey))
        {
            throw new ArgumentException("A request key is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Supplier))
        {
            throw new ArgumentException("A supplier is required.", nameof(request));
        }

        if (request.Lines is null || request.Lines.Count == 0)
        {
            throw new ArgumentException("At least one purchase order line is required.", nameof(request));
        }

        if (request.Lines.Any(line => string.IsNullOrWhiteSpace(line.Sku) || line.Quantity <= 0))
        {
            throw new ArgumentException("Each line requires a SKU and a positive quantity.", nameof(request));
        }
    }

    private static string Fingerprint(string supplier, IReadOnlyList<PurchaseOrderLine> lines)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { supplier, lines }));
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    private sealed record RequestRecord(string Fingerprint, PurchaseOrderSummary Summary);

    private sealed class PurchasingStore
    {
        internal Dictionary<Guid, PurchaseOrderSummary> Orders { get; } = [];
        internal Dictionary<string, RequestRecord> Requests { get; } = new(StringComparer.Ordinal);
        internal Dictionary<Guid, PurchaseOrderPlaced> Outbox { get; } = [];
        internal HashSet<Guid> Published { get; } = [];
    }
}
