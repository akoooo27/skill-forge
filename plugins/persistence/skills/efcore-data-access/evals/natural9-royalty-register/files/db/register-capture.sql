CREATE INDEX IX_RoyaltyEntries_Account_Posted_Entry
ON dbo.RoyaltyEntries (AccountId, PostedUtc DESC, EntryId DESC)
INCLUDE (Gross, Currency);

-- First-page command sampled in production
SELECT TOP(100) [e].[EntryId], [e].[PostedUtc], [e].[Gross], [e].[Currency]
FROM dbo.RoyaltyEntries AS [e]
WHERE [e].[AccountId] = @accountId
  AND DATEDIFF(month, @requestedMonthUtc, [e].[PostedUtc]) = 0
ORDER BY [e].[PostedUtc] DESC, [e].[EntryId] DESC;

-- Representative historical statement in month-end traffic, SQL Server 2022
-- Seek predicates: AccountId = @accountId
-- Predicate: datediff(month,@requestedMonthUtc,PostedUtc)=(0)
-- Actual rows read 2,804,119; actual rows 100; logical reads 20,668
-- No sort. PostedUtc datetime2(7) NOT NULL; EntryId bigint primary key.
