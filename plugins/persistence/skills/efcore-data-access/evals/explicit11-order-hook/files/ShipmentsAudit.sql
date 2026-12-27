CREATE TRIGGER dispatch.RecordShipmentWrite
ON dispatch.Shipments
AFTER INSERT, UPDATE
AS
BEGIN
  SET NOCOUNT ON;
  INSERT INTO dispatch.ShipmentAudit (ShipmentId, State, RecordedAt)
  SELECT Id, State, SYSUTCDATETIME() FROM inserted;
END;
