Production is PostgreSQL 15 at READ COMMITTED. Reassignment is a single UPDATE of "Units"."HoldId"; it can replace a hold even before a cancellation completes. Hold IDs are globally unique and are never issued again. Each cancellation gets a fresh DbContext. A missing unit and a hold mismatch may both be treated as a no-op.

The audit log shows cancellation reading hold A at 10:00:00.120, reassignment committing hold B at 10:00:00.125, cancellation clearing the unit at 10:00:00.132, and a release row for A at 10:00:00.139. In another incident the unit was cleared just before a connection failure while inserting its release row.

ExecuteUpdateAsync sends an UPDATE immediately and returns its affected row count. This path has no ambient transaction or retrying execution strategy.
