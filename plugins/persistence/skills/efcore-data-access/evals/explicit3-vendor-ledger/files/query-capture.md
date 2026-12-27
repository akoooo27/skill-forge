# Export query capture

The service runs .NET 8 with Microsoft.EntityFrameworkCore.SqlServer 8.0.11 on SQL Server 2022. Payments has an enforced composite foreign key (TenantId, VendorId) to Vendors(TenantId, Id). Vendor IDs are allocated per tenant and may repeat. A payment always references a vendor in its own tenant.

The count statement has the Payment tenant predicate and the posting interval. It does not join Vendors. The captured detail SQL below uses a subquery for the required principal navigation. The parameters are populated from the authenticated tenant and the export period.

```sql
SELECT [p].[Id], [v0].[Name], [p].[Amount]
FROM [Payments] AS [p]
INNER JOIN (
    SELECT [v].[TenantId], [v].[Id], [v].[Name]
    FROM [Vendors] AS [v]
    WHERE [v].[TenantId] = @tenant AND [v].[Active] = CAST(1 AS bit)
) AS [v0] ON [p].[TenantId] = [v0].[TenantId] AND [p].[VendorId] = [v0].[Id]
WHERE [p].[TenantId] = @tenant AND [p].[PostedUtc] >= @from AND [p].[PostedUtc] < @to
ORDER BY [p].[Id];
```

In the pinned EF Core release, IgnoreQueryFilters on this query disables every global filter for the query, including both tenant predicates and the active-vendor restriction. The installed package has no overload for disabling a filter by name. In the rehearsal, adding IgnoreQueryFilters alone to the detail restored 518 and also returned tenant 83's payment 520. The navigation still used both columns of the foreign key in the join after changing the query in that rehearsal.
