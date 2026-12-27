SQL Server 2019, EF Core 8.0.8. Each ReadPage invocation is an independent export request. The contract is to return one internally consistent page. Customers may fetch another offset later and get a newer snapshot; cross-request consistency is out of scope. This route uses non-retrying DbContext options and does not reuse the context for another operation. Per-page offsets are capped at 5,000.

The database confirmed snapshot_isolation_state_desc = ON. A retry of the same query inside a snapshot transaction sees the same version of committed data. EF Core 8 split queries with Skip/Take need fully unique ordering to select matching parent rows when the separate statements repeat pagination.

At peak there are around 35 charges and 28 credits per statement. A captured single-query experiment substantially increased bytes read and execution time. Existing split-query runs meet the export latency target.
