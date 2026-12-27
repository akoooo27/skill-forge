using Dispatch.Contracts;
using Dispatch.Web;
using Microsoft.Extensions.Logging;

namespace Dispatch.Orders;

public sealed class OrderHandler(ILogger<OrderHandler> logger, DeliveryController delivery)
{
    public void Handle(DeliveryRequested request)
    {
        logger.LogInformation("Preparing delivery {Id}", request.Id);
        delivery.Submit(request.Address);
    }
}
