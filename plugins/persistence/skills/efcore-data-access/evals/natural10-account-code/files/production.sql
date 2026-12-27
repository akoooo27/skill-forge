CREATE TABLE dbo.Accounts (
  Id bigint NOT NULL PRIMARY KEY,
  AccountCode nvarchar(30) NOT NULL
);
CREATE UNIQUE INDEX IX_Accounts_AccountCode ON dbo.Accounts(AccountCode);
