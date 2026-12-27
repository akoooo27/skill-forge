CREATE TABLE dbo.ParcelInspections (
    SiteId smallint NOT NULL,
    ParcelId bigint NOT NULL,
    Decision nvarchar(16) NOT NULL,
    CheckedUtc datetime2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_ParcelInspections PRIMARY KEY (SiteId, ParcelId)
);
CREATE TABLE dbo.InspectionAudit (
    AuditId bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SiteId smallint NOT NULL,
    ParcelId bigint NOT NULL,
    Decision nvarchar(16) NOT NULL
);
GO
-- Already enabled in the pilot databases only. Audit table has its own identity.
CREATE TRIGGER dbo.TR_ParcelInspections_Audit ON dbo.ParcelInspections AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(Decision) RETURN;
    UPDATE p SET CheckedUtc = SYSUTCDATETIME()
    FROM dbo.ParcelInspections AS p
    JOIN inserted AS i ON p.SiteId = i.SiteId AND p.ParcelId = i.ParcelId;
    INSERT INTO dbo.InspectionAudit (SiteId, ParcelId, Decision)
    SELECT SiteId, ParcelId, Decision FROM inserted;
END;
GO
