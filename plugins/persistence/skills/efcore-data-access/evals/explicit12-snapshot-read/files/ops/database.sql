SELECT snapshot_isolation_state_desc, is_read_committed_snapshot_on
FROM sys.databases WHERE name = DB_NAME();
-- Observed for ManifestProd: ON, 0

-- Existing key and paging index
ALTER TABLE dbo.Manifests ADD CONSTRAINT PK_Manifests PRIMARY KEY (Id);
CREATE INDEX IX_Manifests_HubId_PromisedUtc_Id ON dbo.Manifests(HubId, PromisedUtc, Id);
