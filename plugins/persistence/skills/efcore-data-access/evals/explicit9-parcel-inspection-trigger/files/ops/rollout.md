SQL Server 2022 databases are dedicated to sites, with one common EF Core 8.0.12 model. Triggerless sites intentionally retain the previous CheckedUtc on UPDATE until their auditing rollout. Pilot sites expect the trigger's timestamp and a version usable on a subsequent edit. The HTTP layer already maps DbUpdateConcurrencyException to 409 without retry.

Captured pilot statement:
```sql
UPDATE [ParcelInspections] SET [Decision] = @p0
OUTPUT INSERTED.[CheckedUtc], INSERTED.[RowVersion]
WHERE [SiteId] = @p1 AND [ParcelId] = @p2 AND [RowVersion] = @p3;
```
SQL Server 334 says the UPDATE target cannot have an enabled trigger when the statement contains an OUTPUT clause without INTO. The same statement completes on triggerless sites. The trigger updates the base row again to stamp the timestamp, advancing its SQL Server rowversion. OUTPUT values, where otherwise supported, reflect the row before AFTER triggers execute. The SQLite smoke test has a substitute model without server-generated values, so it does not use the deployed SQL Server write path.

The EF Core 8 table builder can disable the optimized OUTPUT path for an individual SQL Server table. A DBA demo ran an ordinary update with post-update SELECT under the same transaction against both site schemas, observing the final stored generated values. First-party instances roll independently and can be drained site by site.
