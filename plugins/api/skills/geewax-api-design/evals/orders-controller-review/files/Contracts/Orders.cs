namespace Orders.Api.Contracts;

public sealed record OrderLine(string Sku, int Quantity, decimal UnitPrice);

public sealed record OrderDto(
    string Id,
    string CustomerEmail,
    IReadOnlyList<OrderLine> Lines,
    string ShippingAddress,
    string? Notes,
    string? GiftMessage,
    string Status,
    DateTimeOffset CreatedAt);

public sealed record CreateOrderRequest(
    string CustomerEmail,
    IReadOnlyList<OrderLine> Lines,
    string ShippingAddress,
    string PaymentToken,
    string? Notes,
    string? GiftMessage);

public sealed record UpdateOrderRequest(string ShippingAddress, string? Notes, string? GiftMessage);

public sealed record ShipmentDto(string Id, string OrderId, string Carrier, string TrackingNumber);

public sealed record ListShipmentsResponse(IReadOnlyList<ShipmentDto> Results, string NextPageToken);
