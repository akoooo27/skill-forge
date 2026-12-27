-- SQL Server 2022, database compatibility 160, READ_COMMITTED_SNAPSHOT ON.
-- Connection-string options: MultipleActiveResultSets=True; ConnectRetryCount=0.
-- C# registration:
-- services.AddDbContext<PayoutDb>(o => o.UseSqlServer(connectionString,
--     s => s.EnableRetryOnFailure(5)));
-- IDbContextFactory<PayoutDb> is also registered with the same options.

CREATE TABLE PayoutLines (
  Id bigint IDENTITY PRIMARY KEY,
  TenantId int NOT NULL,
  ExternalLineId varchar(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
  ExternalBatchId varchar(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
  PayeeId bigint NOT NULL,
  Currency char(3) NOT NULL,
  Amount decimal(18,2) NOT NULL CHECK (Amount > 0)
);
CREATE UNIQUE INDEX UX_Lines_Tenant_ExternalLine ON PayoutLines(TenantId, ExternalLineId);
CREATE TABLE BatchReceipts (
  Id uniqueidentifier PRIMARY KEY,
  TenantId int NOT NULL,
  ExternalBatchId varchar(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
  CanonicalPayloadHash binary(32) NOT NULL,
  LineCount int NOT NULL,
  Total decimal(22,2) NOT NULL,
  Status varchar(16) NOT NULL CHECK (Status = 'Completed')
);
CREATE UNIQUE INDEX UX_Receipts_Tenant_Batch ON BatchReceipts(TenantId, ExternalBatchId);
-- The EF model maps these two unique indexes and exact precision/column types.
-- No receipt is pre-seeded for an in-flight batch. BatchReceipts.Id is client-generated.
