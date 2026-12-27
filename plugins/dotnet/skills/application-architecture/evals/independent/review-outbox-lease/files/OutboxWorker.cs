public sealed class OutboxWorker(IOutboxStore store, IMailer mailer, TimeProvider clock)
{
    public async Task RunOnce(CancellationToken ct)
    {
        var claim = await store.ClaimOneAsync(clock.GetUtcNow(), TimeSpan.FromSeconds(30), ct);
        if (claim is null) return;
        await mailer.SendAsync(claim.MessageId, claim.To, claim.Body, ct);
        await store.MarkSentAsync(claim.Id, claim.LeaseToken, clock.GetUtcNow(), ct);
    }
}
