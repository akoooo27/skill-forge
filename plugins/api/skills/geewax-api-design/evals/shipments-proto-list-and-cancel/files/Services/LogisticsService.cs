using Grpc.Core;
using Logistics.V1;

namespace Logistics.Api.Services;

public sealed class LogisticsService : V1.LogisticsService.LogisticsServiceBase
{
    private static readonly List<Carrier> Carriers =
    [
        new() { Name = "carriers/dhl", DisplayName = "DHL", Active = true },
    ];

    private static readonly List<Shipment> Shipments = [];

    public override Task<Carrier> GetCarrier(GetCarrierRequest request, ServerCallContext context) =>
        Task.FromResult(Carriers.FirstOrDefault(c => c.Name == request.Name)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"{request.Name} not found")));

    public override Task<ListCarriersResponse> ListCarriers(ListCarriersRequest request, ServerCallContext context)
    {
        if (request.MaxPageSize < 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "max_page_size must not be negative"));

        // Filtering and page tokens are stubbed in this sample.
        var response = new ListCarriersResponse();
        response.Carriers.AddRange(Carriers.Take(request.MaxPageSize == 0 ? 25 : Math.Min(request.MaxPageSize, 500)));
        return Task.FromResult(response);
    }

    public override Task<Shipment> GetShipment(GetShipmentRequest request, ServerCallContext context) =>
        Task.FromResult(Shipments.FirstOrDefault(s => s.Name == request.Name)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"{request.Name} not found")));

    public override Task<Shipment> CreateShipment(CreateShipmentRequest request, ServerCallContext context)
    {
        var shipment = request.Shipment.Clone();
        shipment.Name = $"shipments/{Guid.NewGuid():N}"[..20];
        shipment.Status = Shipment.Types.Status.Created;
        shipment.CreateTime = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow);
        Shipments.Add(shipment);
        return Task.FromResult(shipment);
    }
}
