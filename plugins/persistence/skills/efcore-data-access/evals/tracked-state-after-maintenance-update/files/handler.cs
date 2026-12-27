// Method body runs inside the caller's already-open transaction.
var audit = new AuditEntry { AccountId = accountId };
db.AuditEntries.Add(audit);
var account = await db.Accounts.SingleAsync(a => a.Id == accountId, ct);
await db.Database.ExecuteSqlInterpolatedAsync(
    $"UPDATE dbo.Accounts SET State = {(int)AccountState.Dormant} WHERE Id = {accountId}", ct);
var refreshed = await db.Accounts.SingleAsync(a => a.Id == accountId, ct);
audit.Description = DormancyRule.Describe(refreshed.State);
await db.SaveChangesAsync(ct);
