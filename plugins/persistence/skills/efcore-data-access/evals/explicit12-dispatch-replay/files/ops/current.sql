CREATE TABLE dbo.Dispatch (
  Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  TenantId int NOT NULL,
  Parcel nvarchar(64) NOT NULL
);
CREATE TABLE dbo.Outbox (
  Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  DispatchId bigint NOT NULL REFERENCES dbo.Dispatch(Id),
  EventType nvarchar(40) NOT NULL
);
