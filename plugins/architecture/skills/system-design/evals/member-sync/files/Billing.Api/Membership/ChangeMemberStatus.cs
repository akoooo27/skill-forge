using Microsoft.EntityFrameworkCore;

namespace Billing.Api.Membership;

internal sealed class ChangeMemberStatus(BillingDbContext db)
{
    public async Task HandleAsync(Guid memberId, MemberStatus status, CancellationToken ct)
    {
        var member = await db.Members.SingleAsync(m => m.Id == memberId, ct);
        if (member.Status == status)
            return;

        member.Status = status;
        await db.SaveChangesAsync(ct);
    }
}
