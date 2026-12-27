SELECT SERVERPROPERTY('ProductMajorVersion') AS EngineMajor, DB_NAME() AS DatabaseName,
       compatibility_level
FROM sys.databases
WHERE name = DB_NAME();
-- Modern slot: 16 | AssetsCurrent    | 160
-- Legacy slot: 16 | AssetsArchiveApp | 120

-- Captured EF command, parameter values omitted
SELECT [a].[Id], [a].[DisplayName] FROM [Assets] AS [a]
WHERE [a].[TenantId] = @tenantId AND [a].[Id] IN (
  SELECT [i].[value] FROM OPENJSON(@ids) WITH ([value] bigint '$') AS [i]
)
ORDER BY [a].[Id];
