# QO-193 dock counts allocation patch

During a warehouse load test, `GET /dock-counts` exceeded its allocation baseline. The ticket proposes placing AsNoTracking immediately after db.Docks to eliminate tracking allocations. The release is accepting measured performance improvements for this endpoint. No read or output contract changes are requested.

The endpoint returns one row per open dock with the number of appointments whose start is within the requested UTC interval. It gets a fresh scoped OperationsDb and calls only GetAsync from DockCounts.cs. No other application code uses that instance during the request. The context default QueryTrackingBehavior is TrackAll. The related Appointments list is a mapped navigation.

The deployed packages are Microsoft.EntityFrameworkCore.SqlServer 8.0.11 on .NET 8 and SQL Server 2022. EF Core tracks materialized entity instances in a tracking query, including entities in a custom result when one is materialized. A projection consisting entirely of scalars assembled into an unmapped record does not materialize an entity for tracking. The scalar Count used by this endpoint translates into SQL.
