Production is PostgreSQL 16.4 with the Npgsql EF Core 8 provider in the project. Default Npgsql retrying execution strategy is off. District 8, shift 514 already existed and remains in service. Starting a new shift seeds at least one operator. No other live flow disables or deletes release authorizations. The supervisor endpoint and revocation consumer are hosted in separate processes. The contract requires at least one enabled authorization throughout any existing shift.

| Backend | Transaction operations in order |
| --- | --- |
| 319 | BEGIN REPEATABLE READ; find operator 44 enabled; COUNT enabled → 2 |
| 427 | BEGIN REPEATABLE READ; find operator 63 enabled; COUNT enabled → 2 |
| 319 | UPDATE operator 44 → disabled; COMMIT |
| 427 | UPDATE operator 63 → disabled; COMMIT |

A post-incident query found zero enabled rows for district 8, shift 514. Shift keys are only unique within a district. The existing `Shifts` table has primary key ("DistrictId", "ShiftId") and one durable row per live shift. No database triggers participate.

A staging isolation probe on the same PostgreSQL version found that disjoint-row writes can both commit under REPEATABLE READ even when the same predicate was consulted. Under SERIALIZABLE the probe can abort one transaction with SQLSTATE 40001 at statement or commit time. Under READ COMMITTED a statement issued after a waiter acquires a parent-row lock gets a fresh snapshot.
