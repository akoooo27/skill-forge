CREATE TABLE directory.Customers (
    Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    AccountId bigint NOT NULL,
    ExternalKey nvarchar(64) COLLATE Latin1_General_100_CI_AS NOT NULL
);

CREATE UNIQUE INDEX UX_Customers_Account_Key
ON directory.Customers (AccountId, ExternalKey);

-- Nightly export query in release 0 and release 1
SELECT Id, AccountId, ExternalKey FROM directory.Customers;
