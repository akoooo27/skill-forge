namespace Parcel.Worker;

public sealed class QueueWorker(IParcelQueue queue, ParcelHandler handler)
{
    public async Task RunOne(CancellationToken cancellationToken)
    {
        var item = await queue.Receive(cancellationToken);
        await handler.Process(item, cancellationToken);
        await queue.Complete(item, cancellationToken);
    }
}
