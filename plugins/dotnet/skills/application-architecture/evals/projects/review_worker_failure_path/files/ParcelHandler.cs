using Microsoft.Extensions.Logging;

namespace Parcel.Worker;

public sealed class ParcelHandler(IParcelSender sender, ILogger<ParcelHandler> logger)
{
    public async Task Process(ParcelItem item, CancellationToken cancellationToken)
    {
        try
        {
            await sender.Send(item, cancellationToken);
        }
        catch (TimeoutException ex)
        {
            logger.LogError(ex, "Parcel send timed out for {ParcelId}", item.Id);
            return;
        }
    }
}
