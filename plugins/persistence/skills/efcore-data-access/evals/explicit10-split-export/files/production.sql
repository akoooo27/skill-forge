ALTER DATABASE Ledger SET ALLOW_SNAPSHOT_ISOLATION ON;
-- Checked on the writer and the export destination.
-- Statements.Id is the clustered primary key.
CREATE INDEX IX_Statements_Tenant_Created_Id
  ON dbo.Statements(TenantId, CreatedUtc, Id);
CREATE INDEX IX_Charges_StatementId ON dbo.Charges(StatementId);
CREATE INDEX IX_Credits_StatementId ON dbo.Credits(StatementId);
