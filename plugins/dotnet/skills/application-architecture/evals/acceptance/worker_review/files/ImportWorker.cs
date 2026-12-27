public sealed class ImportWorker(ILeaseStore _store, IHandler _handler, string _workerId)
{
    public async Task RunOnce(CancellationToken ct)
    {
        var claim = await _store.TryClaimAsync(ct);
        if (claim is null) return;
        if (claim.Owner != _workerId) return;

        var item = await _store.LoadAsync(claim.Id, ct);
        if (item is null) return;
        await _handler.Handle(item, ct);
        await _store.CompleteAsync(claim, ct);
    }
}
