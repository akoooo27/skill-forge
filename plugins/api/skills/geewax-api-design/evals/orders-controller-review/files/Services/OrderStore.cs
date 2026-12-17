using System.Collections.Concurrent;
using Orders.Api.Contracts;

namespace Orders.Api.Services;

public sealed class OrderStore
{
    public ConcurrentDictionary<string, OrderDto> Orders { get; } = new();
    public ConcurrentDictionary<string, ShipmentDto> Shipments { get; } = new();
}
