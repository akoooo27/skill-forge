CREATE TABLE dbo.Branches (
  Id bigint NOT NULL CONSTRAINT PK_Branches PRIMARY KEY,
  OrgId int NOT NULL,
  BranchCode nvarchar(20) COLLATE Latin1_General_100_BIN2 NOT NULL,
  Retired bit NOT NULL,
  CONSTRAINT AK_Branches_OrgId_BranchCode UNIQUE (OrgId, BranchCode)
);
CREATE TABLE dbo.LedgerEntries (
  Id bigint NOT NULL CONSTRAINT PK_LedgerEntries PRIMARY KEY,
  OrgId int NOT NULL,
  BranchCode nvarchar(20) COLLATE Latin1_General_100_BIN2 NULL,
  Amount decimal(19,4) NOT NULL,
  CONSTRAINT FK_LedgerEntries_Branches_OrgId_BranchCode
    FOREIGN KEY (OrgId, BranchCode) REFERENCES dbo.Branches (OrgId, BranchCode)
    ON DELETE NO ACTION
);
