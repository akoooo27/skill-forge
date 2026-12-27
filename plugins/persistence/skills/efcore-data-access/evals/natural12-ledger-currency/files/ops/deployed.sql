CREATE TABLE dbo.SettlementRoute (
  Id int NOT NULL CONSTRAINT PK_SettlementRoute PRIMARY KEY,
  CurrencyCode char(3) NOT NULL
);
CREATE TABLE dbo.LedgerEntry (
  Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_LedgerEntry PRIMARY KEY,
  RouteId int NOT NULL REFERENCES dbo.SettlementRoute(Id),
  AmountMinor bigint NOT NULL
);

-- The settlement worker's current INSERT, as observed in the trace:
INSERT dbo.LedgerEntry (RouteId, AmountMinor) VALUES (@route, @amount);

-- Sample of existing route mappings and booked entries:
-- RouteId | CurrencyCode | Example LedgerEntry.Id | AmountMinor
--      11 | USD          |                 914022 |        1299
--      18 | JPY          |                 914023 |        6500
--      32 | EUR          |                 914024 |        2800
