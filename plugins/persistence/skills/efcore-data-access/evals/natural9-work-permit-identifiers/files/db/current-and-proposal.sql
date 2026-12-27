CREATE TABLE dbo.Permits (
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Permits PRIMARY KEY,
    CustomerId int NOT NULL
);
CREATE TABLE dbo.PermitAttachments (
    AttachmentId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_PermitAttachments PRIMARY KEY,
    PermitId int NOT NULL,
    CONSTRAINT FK_PermitAttachments_Permits FOREIGN KEY (PermitId) REFERENCES dbo.Permits(Id)
);
CREATE INDEX IX_PermitAttachments_PermitId ON dbo.PermitAttachments(PermitId);

-- The proposal calls for widening both IDs in place, rebuilding constraints and
-- indexes, then starting the new binaries while leaving legacy binaries online.
-- No compatibility object or allocator change is included.
