public sealed class LeaseStore(QueueDb _db)
{
    public async Task<Claim?> TryClaimAsync(CancellationToken ct)
    {
        try { return await _db.ClaimNextAsync(ct); }
        catch (Exception) { return null; }
    }
}
