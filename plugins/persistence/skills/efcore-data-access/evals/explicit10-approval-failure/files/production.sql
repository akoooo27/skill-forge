CREATE TABLE dbo.Approvals (
  Id int PRIMARY KEY,
  Approved bit NOT NULL,
  Version rowversion NOT NULL
);
CREATE TABLE dbo.AuditEntries (
  Id int IDENTITY PRIMARY KEY,
  ApprovalId int NOT NULL REFERENCES dbo.Approvals(Id)
);
