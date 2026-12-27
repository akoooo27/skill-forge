All dispatcher queries use EF Core and Microsoft.EntityFrameworkCore.SqlServer 8.0.11. Development and production report SQL Server 2019. SELECT compatibility_level FROM sys.databases returned 150 in development and 120 for the production routing database, which was restored from an older backup. The DBAs will not change production compatibility level until the next maintenance window. Other services also use this database but have independent application configuration. This dispatcher can receive zero to 32 integer route numbers per call. Route numbers can overlap between tenants. Duplicate numbers in the request must not duplicate route IDs. The query must remain server-filtered. Empty requests should return an empty list.

The deployed error is "Incorrect syntax near '$'." Excerpt from the failed command:

    WHERE [r].[TenantId] = @__tenantId_0 AND [r].[Enabled] = CAST(1 AS bit)
    AND [r].[RouteNumber] IN (
        SELECT [j].[value]
        FROM OPENJSON(@__routeNumbers_1) WITH ([value] int '$') AS [j]
    )

The EF Core 8 SQL Server provider uses OPENJSON for this parameterized collection when configured for the default modern compatibility level. OPENJSON requires database compatibility level 130 or higher. Passing UseCompatibilityLevel(120) through the SQL Server options configures provider translation for this dispatcher context and reverts this lookup to the pre-EF8 IN form. It does not alter sys.databases. The TranslateParameterizedCollectionsToConstants option was introduced in EF Core 9. The application team can edit dispatcher configuration but cannot upgrade packages or change the database this week.

During incident response one engineer proposed installing the newest SQL Server driver, and another proposed using TranslateParameterizedCollectionsToConstants.
