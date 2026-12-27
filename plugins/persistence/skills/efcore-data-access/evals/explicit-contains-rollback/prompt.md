We need a read-only incident review and a deployable mitigation for one EF Core 7 to 8 regression. Version 8 must stay because the shared release requires it. We cannot change database compatibility settings in this incident. The query must stay parameterized at the application API and no customer identifiers may be written to application logs.

The service uses one SQL Server provider but routes to either of two databases on the same SQL Server engine version. The route is known before constructing the context and can come from a verified static shard registry. One context does not change databases after construction. Today the SQL provider configuration is shared across routes.

    var ids = request.CustomerIds; // 0 to 1500 validated integer IDs
    return db.Invoices
        .Where(i => i.TenantId == tenantId && ids.Contains(i.CustomerId))
        .OrderByDescending(i => i.IssuedAt).ThenByDescending(i => i.Id)
        .Take(50).Select(i => new InvoiceRow(i.Id, i.IssuedAt));

Core-west uses database compatibility 160. Core-legacy uses database compatibility 120. In the deployed EF 8 build, captured command shapes on both are the same:

    WHERE [i].[TenantId] = @t AND [i].[CustomerId] IN (
        SELECT [x].[value] FROM OPENJSON(@ids) WITH ([value] int '$') AS [x]
    )

West succeeds. Legacy errors near '$' only for this endpoint. A captured replay on a sanitized DB shows the provider's JSON collection translation fails at compatibility 120, succeeds at 160, and enabling provider option UseCompatibilityLevel(120) on a separately constructed EF 8 context produces a compatible IN-list translation for that DB. Its empty-list behavior was not replayed. Provider option affects the client SQL dialect and sends no ALTER DATABASE. A neighboring application on an older provider still succeeds on both databases. West query-store samples show that switching it back to literal IN-list SQL could cause plan-cache churn with its much higher request diversity. We prohibit logging sensitive SQL literals. Command shape capture on sanitized fixtures is permitted.

Provide the incident diagnosis, a concrete configuration or equivalent compatible mitigation, rollout and rollback steps, and targeted correctness/performance checks. Account for route changes between requests, context factories or pooling if used, and the large-ID and empty-ID cases. Avoid customer identifier logging and any proposed global settings change affecting other workloads.
