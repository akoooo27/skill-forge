Production uses EF Core 8.0 with Microsoft.EntityFrameworkCore.SqlServer. The database has READ_COMMITTED_SNAPSHOT ON. The booking transaction uses the provider default READ COMMITTED isolation, which reads a statement snapshot under this setting. A SELECT SUM does not take transaction-duration key-range locks at this isolation level.

Both replicas accepted a booking against site 71 within nine milliseconds. The gateway assigned distinct request IDs. The database capture contains the reservation counts and transaction order.
