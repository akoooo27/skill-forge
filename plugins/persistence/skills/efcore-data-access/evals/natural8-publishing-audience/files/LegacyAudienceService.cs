using Microsoft.EntityFrameworkCore;

public sealed class LegacyAudienceService(PublishingDb db)
{
    public Task<bool> IsVisible(Guid tenant, long document, long audience, CancellationToken ct) =>
        db.Documents.AnyAsync(d => d.TenantId == tenant && d.Id == document
            && d.AudienceId == audience, ct);

    public Task<int> Assign(Guid tenant, long document, long? audience, CancellationToken ct) =>
        db.Documents.Where(d => d.TenantId == tenant && d.Id == document)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.AudienceId, audience), ct);
}
