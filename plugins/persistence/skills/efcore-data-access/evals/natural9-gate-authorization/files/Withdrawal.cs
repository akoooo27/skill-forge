using System.Data;
using Microsoft.EntityFrameworkCore;

namespace RiverOps;

public sealed class Withdrawal(IDbContextFactory<ShiftDb> contexts)
{
    public Task<WithdrawalResult> AcceptSupervisorRequest(int districtId, long shiftId,
        int operatorId, CancellationToken stop) => Withdraw(districtId, shiftId, operatorId, stop);

    public Task<WithdrawalResult> ApplyRevocationNotice(int districtId, long shiftId,
        int operatorId, CancellationToken stop) => Withdraw(districtId, shiftId, operatorId, stop);

    private async Task<WithdrawalResult> Withdraw(int districtId, long shiftId,
        int operatorId, CancellationToken stop)
    {
        await using var db = await contexts.CreateDbContextAsync(stop);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, stop);
        var enabled = db.ReleaseAuthorizations.Where(a =>
            a.DistrictId == districtId && a.ShiftId == shiftId && a.Enabled);

        var selected = await enabled.SingleOrDefaultAsync(a => a.OperatorId == operatorId, stop);
        if (selected is null)
            return WithdrawalResult.AlreadyInactive;
        if (await enabled.CountAsync(stop) == 1)
            return WithdrawalResult.LastAuthorization;

        selected.Enabled = false;
        await db.SaveChangesAsync(stop);
        await tx.CommitAsync(stop);
        return WithdrawalResult.Withdrawn;
    }
}

public enum WithdrawalResult { AlreadyInactive, LastAuthorization, Withdrawn }
