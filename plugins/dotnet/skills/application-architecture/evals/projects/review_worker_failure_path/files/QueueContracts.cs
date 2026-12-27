namespace Parcel.Worker;

public sealed record ParcelItem(Guid Id, string Destination);

public interface IParcelQueue
{
    Task<ParcelItem> Receive(CancellationToken cancellationToken);
    Task Complete(ParcelItem item, CancellationToken cancellationToken);
}

public interface IParcelSender
{
    Task Send(ParcelItem item, CancellationToken cancellationToken);
}
