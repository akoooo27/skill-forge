Review this proposed EF Core migration for our PostgreSQL dispatch service. Return a read-only rollout plan and release gates. We need a rolling deployment, writes throughout, and 48 hours of app rollback. Long table-wide blocking work cannot run during a release. Workers and API instances roll independently.

Today Dispatches has NOT NULL IsOnHold boolean DEFAULT false. Version 21 reads and writes that column for updates and uses it or the default on insert. It does not name any new column. Version 22 will read and write Status, a new column. Open and Held map exactly to false and true. A third status, Deferred, must ship behind a feature flag and has no boolean representation. The flag is externally managed and can remain off. We can add database-side synchronization and deploy several migrations. Both versions perform ordinary row writes and use the primary for dispatch state.

The generated migration is currently:

    RenameColumn("IsOnHold", "Dispatches", "Status")
    AlterColumn<string>("Status", "Dispatches", nullable: false, defaultValue: "Open")

The backfill alternative under discussion adds a nullable shadow column, selects ID and IsOnHold in 5,000-row chunks, computes Status in the worker, then updates Status by ID. It installs triggers after the batch job has finished. A dry run on the primary had this ordering:

    t1 backfill worker reads dispatch 74: IsOnHold=false, Status=NULL
    t2 version 21 commits IsOnHold=true
    t3 backfill worker commits Status='Open'

Operational facts verified by our DBA for this database version:
- Adding a nullable column with no default is metadata-only once it gets a short DDL lock. Use short lock timeouts and retry when a conflicting transaction prevents the lock.
- A BEFORE row trigger can assign both column values in the same transaction. The row's old and new values are available for updates. For inserts, a missing nullable Status is NULL, while an omitted IsOnHold has already acquired the false default.
- A conditional UPDATE of a row rechecks its predicate against the latest version if it waited for another ordinary writer. An UPDATE can compute its assignment from the row at execution time or operate on rows locked for the batch.
- A CHECK constraint added NOT VALID can avoid an initial table scan. It immediately checks new or updated rows. On this DB version, validating a suitable non-null CHECK before SET NOT NULL lets SET NOT NULL skip its scan, although it still needs a short DDL lock. Running plain SET NOT NULL on a 180M-row clone blocked writes long enough to fail deployment.
- A worker batch may crash after commit and before reporting progress. There are new inserts throughout backfill.

Specify what each database and app version can read or write in each phase. Explain how mixed-version writes and inserts remain consistent, what stops the stale-worker race, how to resume and verify the backfill, and when it is safe to enforce the contract, enable Deferred, or remove IsOnHold. Include the rollback boundary and checks you would run before each cutover.
