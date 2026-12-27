CREATE TABLE dbo.Seals (
    AccountId int NOT NULL,
    SealNumber bigint NOT NULL,
    Condition int NOT NULL,
    VerifiedUtc datetime2(7) NOT NULL,
    CONSTRAINT PK_Seals PRIMARY KEY (AccountId, SealNumber)
);
-- Consecutive command captures from the same worker
-- Request A params: @__accountId=10, @__sealNumber=912; returns condition 1.
-- Request B params: @__accountId=20, @__sealNumber=912; returns condition 3.
SELECT TOP(1) [s].[SealNumber], [s].[Condition], [s].[VerifiedUtc]
FROM [Seals] AS [s]
WHERE [s].[AccountId] = @__accountId AND [s].[SealNumber] = @__sealNumber;
