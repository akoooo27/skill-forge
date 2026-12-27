CREATE TABLE Events (Id uniqueidentifier NOT NULL PRIMARY KEY);
CREATE TABLE Reservations (
  EventId uniqueidentifier NOT NULL REFERENCES Events(Id),
  CustomerId uniqueidentifier NOT NULL,
  CreatedUtc datetime2 NOT NULL,
  CONSTRAINT PK_Reservations PRIMARY KEY (EventId, CustomerId)
);
-- Application limit: at most 100 reservations per event.
