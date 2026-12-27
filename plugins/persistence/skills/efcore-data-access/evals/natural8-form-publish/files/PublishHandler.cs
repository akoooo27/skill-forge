using Microsoft.EntityFrameworkCore;

public sealed record PublishCommand(Guid FormId, Guid DraftId, Guid? ExpectedCurrentId);

public sealed class PublishHandler(FormsDb db, TimeProvider clock)
{
    public async Task<int> Handle(Guid tenantId, PublishCommand request, CancellationToken ct)
    {
        var form = await db.Forms.SingleOrDefaultAsync(
            x => x.TenantId == tenantId && x.Id == request.FormId, ct);
        if (form is null) return 404;
        var draft = await db.Versions.SingleOrDefaultAsync(
            x => x.TenantId == tenantId && x.FormId == form.Id && x.Id == request.DraftId, ct);
        if (draft is null) return 404;
        if (draft.PublishedAt is not null || form.CurrentVersionId != request.ExpectedCurrentId)
            return 409;

        draft.PublishedAt = clock.GetUtcNow();
        form.CurrentVersionId = draft.Id;
        await db.SaveChangesAsync(ct);
        return 204;
    }
}
