# Provider verification

The independent run on 2026-12-27 used

```sh
bash plugins/persistence/skills/efcore-data-access/examples/run.sh both
```

The script copied the sources into a temporary directory, built Release, ran SQLite files there, and started a disposable PostgreSQL container with a generated password and a loopback-only random port. Its exit trap removed the directory and container. No application database was used. The initial unmodified-source rerun included the replay, direct stocktake, tracked rollback and overlap-writer checks described below. Build: zero warnings, zero errors; reported build time 0.11 seconds. Final markers: `PASS sqlite` and `PASS postgres`; both commands exited zero. Raw logs are retained outside the plugin as `final-provider.log` and `final-v.log` in the verification workspace.

The extended migration run repeated both engines with the same versions. It added the required-column and late-edit checks in the migration row. Timings below refer to the initial run.

These are scoped experimental observations of these sources, inputs and versions. They are not additional book-derived guidance or a claim about other provider releases.

## Independent version variables

| Variable | SQLite run (S) | PostgreSQL run (P) |
|---|---|---|
| Actual database product/version | SQLite `3.53.3`, from the open connection's `ServerVersion` | PostgreSQL `18.6 (Debian 18.6-1.pgdg13+2)`, from the open connection's `ServerVersion` |
| Resolved EF Core | `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.Relational` `10.0.15`; runtime assembly `10.0.15.0` | Same |
| Resolved provider | `Microsoft.EntityFrameworkCore.Sqlite` / `.Sqlite.Core` `10.0.15` | `Npgsql.EntityFrameworkCore.PostgreSQL` `10.0.4`; `Npgsql` `10.0.4` |
| Additional resolved native dependency | `SQLitePCLRaw.*` `2.1.13` | Docker image `postgres:18.6`, Linux arm64; digest `sha256:e3d24f6906d0760bf4da0dae872415391ededefad23fd471c47dc53b0ddf3c42` |
| Project target | `net11.0` | `net11.0` |
| Execution environment | .NET SDK `11.0.101`, runtime `11.0.1`, macOS `27.3`, arm64 | Same .NET host; engine inside Docker |

The .NET target, EF Core package, provider package and engine versions above were checked separately. The project uses EF Core 10 on a .NET 11 host; the target does not identify the EF Core version.

## Scenario matrix

S and P below refer to the complete environments above. Each method runs once per provider; assertions throw and fail the process if an expected outcome differs.

| Exact scenario | Database / status | Captured SQL evidence | Observed outcome | Provider differences / limits |
|---|---|---|---|---|
| `Scenarios.Reservations()` in [Writes.cs](Writes.cs) | S: passed; P: passed | `UPDATE "ReservationStock" SET "Available" = …, "Revision" = … WHERE "Id" = … AND "Revision" = …` | CHECK and foreign-key violations were rejected with asserted provider error codes. Unchanged token reproduced two claims against one unit. Advancing the token admitted the first writer, rejected the stale writer, and left `(available, claims) = (0,1)`. Retries whose first lookup missed the commit were recognized with either zero or one unit left, ending at `(0,1)` and `(1,1)`; a different buyer was rejected after the last unit. A stocktake without a revision change was lost to a stale tracked writer, ending at `(0,1)`. Guarded `ExecuteUpdate` returned row counts `1` then `0`; the stale tracked writer conflicted, preserving `(4,0)`. | S emitted `RETURNING 1`; P batched claim insertion and stock update without that clause. CHECK/FK codes: S `275`/`787`; P `23514`/`23503`. The duplicate-key failure left stock unchanged on both. Writers use controlled stale views, not simultaneous threads. |
| `Scenarios.Orders()` in [Queries.cs](Queries.cs) | S: passed; P: passed | Tenant predicate; composite tenant/customer join; correlated line/payment totals and latest shipment subquery; compound seek predicate shown below | Six scoped orders versus twelve with the filter bypassed; correct tenant customer. Explicit N+1 used seven commands; the projection used one with the same totals and expected related data. Date-only cursor skipped tied orders; compound cursor visited `4,3,2,1,6,5` exactly once. | S quoted aliases and used `COUNT(*)` / `SUM`; P used `count(*)::int` and `COALESCE(sum(...),0.0)::bigint`. Both translated the tested shape. No pagination execution plan was captured. |
| `Scenarios.Settlement()` in [Writes.cs](Writes.cs) | S: passed; P: passed | Original-revision predicate on `UPDATE "SettlementAccounts"`; P also batched receipt update | Without a shared transaction, injected failure left `(debit, credit, posted) = (700,200,false)`. With it, failure restored `(1000,200,null)` in a fresh context, while the original context still held a debit balance of `700`. Stale credit rejected settlement and preserved the competing deposit: `(1000,250,null)`. Success produced `(700,500,true)`, conserving 1200 cents. | S emitted individual updates with `RETURNING 1`; P's displayed command included account and receipt updates. Durable state was checked separately after disposal. No deadlock, retry or isolation-level experiment. |
| `Scenarios.Report()` in [Queries.cs](Queries.cs) | S: passed; P: passed | Identical logical filter/order/projection; actual plans and measurements below | All before/after repetitions returned the same ordered 120 rows from 24,000 seeded rows. Both plans changed after creating `(TenantId, State, Sequence, Id)`. | S: `SCAN` plus temporary sort to indexed `SEARCH`. P: `Seq Scan` plus `Sort` to `Index Scan`. P used estimated `EXPLAIN`, not `EXPLAIN ANALYZE`; estimates are not measured rows or I/O. |
| `Scenarios.Evolution()` in [Evolution.cs](Evolution.cs) | S: passed; P: passed | `ALTER TABLE "Clients" ADD "DisplayName" …`; `UPDATE "Clients" SET "DisplayName" = "Name" WHERE "DisplayName" IS NULL` | Disposable drop/add retained two rows but erased their names. Expansion admitted an old writer and a new writer supplying both required `Name` and new `DisplayName`; the legacy reader saw the new `Jo` row. In the extended run a late edit to `Jodi` made a new-first fallback return stale `Jo`. Reading `Name` saw `Jodi`. After draining old writes the lab reconciled differing populated values. Resume after an interrupted copy preserved `Ari,Lina,Sam,Jodi` and the three-entry migration history. | S generated `TEXT NULL`; P generated `text`. The destructive reproduction used raw DDL. Actual migration classes performed expansion and repair. Overlap used raw SQL. The extended run rejected inserts omitting required `Name` with S extended code `1299` and P SQLSTATE `23502`. No contract phase, rolling application deployment, rollback or backup restoration was executed. |
| `Scenarios.Legacy()` in [Writes.cs](Writes.cs) | S: passed; P: passed | Server `WHERE Active`, ordered two-column projection; full update versus `SET "DisplayName" = …` | Projection preserved two visible contacts and code order. Detached full-entity update reproduced loss of unsubmitted code/notes and deactivation. Tracked edit changed only the submitted name and preserved code, active flag and notes; its SQL omitted those columns. | S used `RETURNING 1`; P did not. Ordering equivalence is demonstrated only for the fixture's ASCII codes with equal-length numeric suffixes. Abstraction removal and general collation equivalence were not tested. |

## Captured SQL excerpts

Parameter values in EF command logs were redacted. The following abbreviations preserve the relevant executed command shape; assertions verify the resulting state independently.

Reservation, SQLite:

```sql
UPDATE "ReservationStock" SET "Available" = @p0, "Revision" = @p1
WHERE "Id" = @p2 AND "Revision" = @p3
RETURNING 1;
```

Reservation, PostgreSQL (single captured command containing both statements):

```sql
INSERT INTO "ReservationClaims" ("RequestId", "StockId")
VALUES (@p0, @p1);
UPDATE "ReservationStock" SET "Available" = @p2, "Revision" = @p3
WHERE "Id" = @p4 AND "Revision" = @p5;
```

Direct stocktake, PostgreSQL; SQLite quoted alias `r`. Unlike the tracked update above, this command had no `RETURNING` clause. The assertions separately checked affected counts `1` and `0` and the waiting buyer's conflict:

```sql
UPDATE "ReservationStock" AS r
SET "Available" = @p, "Revision" = @p3
WHERE r."Id" = @item_Id AND r."Revision" = @item_Revision
```

Orders, PostgreSQL excerpt; SQLite used the same predicate with quoted aliases:

```sql
WHERE q."TenantId" = @ef_filter__QueryTenantId
  AND q."PlacedAt" <= @cursor_PlacedAt
  AND (q."PlacedAt" < @cursor_PlacedAt OR q."Id" < @cursor_Id)
ORDER BY q."PlacedAt" DESC, q."Id" DESC
LIMIT @p
```

Legacy, PostgreSQL; SQLite added `RETURNING 1`:

```sql
-- Full detached entity: all four mapped writable fields appeared.
UPDATE "LegacyDirectory"
SET "Active" = @p0, "Directory_Code" = @p1,
    "DisplayName" = @p2, "InternalNotes" = @p3
WHERE "Id" = @p4;
-- Loaded entity with one edited property:
UPDATE "LegacyDirectory" SET "DisplayName" = @p0 WHERE "Id" = @p1;
```

## Reporting plan and timing observations

The executed query selected only `Id`, `Sequence` and `AmountCents`, filtered `TenantId = 701 AND State = 1 AND Sequence >= 18000`, and ordered by `Sequence, Id`. Both sides ran `ANALYZE query_report`. Before/after output:

```text
SQLite before:
SCAN q
USE TEMP B-TREE FOR ORDER BY
SQLite after:
SEARCH q USING INDEX ix_query_report_tenant_state_sequence_id
  (TenantId=? AND State=? AND Sequence>?)

PostgreSQL before:
Sort (cost=1130.14..1130.44 rows=120 width=16)
  Sort Key: "Sequence", "Id"
  Seq Scan on query_report q (cost=0.00..1126.00 rows=120 width=16)
    Filter: (("Sequence" >= 18000) AND ("TenantId" = 701) AND ("State" = 1))
PostgreSQL after:
Index Scan using ix_query_report_tenant_state_sequence_id on query_report q
  (cost=0.29..285.75 rows=120 width=16)
  Index Cond: (("TenantId" = 701) AND ("State" = 1) AND ("Sequence" >= 18000))
```

Five measured materializations per side, milliseconds, excluding one warm-up on each side:

| Engine | Before index | After index |
|---|---|---|
| SQLite | 1.397, 1.317, 1.353, 1.357, 1.381 | 0.597, 0.514, 0.597, 0.494, 0.488 |
| PostgreSQL | 1.105, 1.069, 1.051, 0.992, 0.961 | 0.429, 0.429, 0.453, 0.430, 0.430 |

These measurements include provider, transport and materialization overhead under warm caches on one host; the version lab was launched concurrently on the host. They support only this experiment's before/after observation. They do not rank providers or establish general speedups. Neither physical read counts nor write overhead were measured.

## Earlier/current EF Core comparison

The separate [version lab](versions/Program.cs) passed using

```sh
bash plugins/persistence/skills/efcore-data-access/examples/versions/run.sh
```

Both builds targeted `net11.0` on the same SDK/runtime above. `Filter.csproj` selected `Microsoft.EntityFrameworkCore.Sqlite` `9.0.15` then `10.0.15`, with `SQLitePCLRaw.bundle_e_sqlite3` `2.1.13`; runtime output independently reported matching EF and SQLite-provider assemblies (`9.0.15.0` and `10.0.15.0`). Both used the relational SQLite engine `3.53.3` through an open `:memory:` connection, not EF's InMemory provider. Both builds had zero warnings/errors and both ended `PASS archive`.

| Version / status | Scope experiment and observed result | Captured SQL |
|---|---|---|
| EF Core / SQLite provider `9.0.15`: passed | Combined team/closed/restricted filter returned `1`. Unqualified `IgnoreQueryFilters()` exposed `1,2,3,4,5`. Restoring both team and unrestricted predicates returned `1,2`, excluding restricted ticket `5`. | Original included team, `NOT Closed` and `NOT Restricted`; bypass had no `WHERE`; correction `WHERE "t"."Team" = @__db_Team_0 AND NOT ("t"."Restricted")`. |
| EF Core / SQLite provider `10.0.15`: passed | Named team/closed/restricted filters returned `1`. Unqualified bypass exposed `1,2,3,4,5`. `IgnoreQueryFilters(["Closed"])` retained team and restricted filters, returning `1,2`. | Original included team, `NOT Closed` and `NOT Restricted`; bypass had no `WHERE`; selective bypass `WHERE "t"."Team" = @ef_filter__Team AND NOT ("t"."Restricted")`. |

This comparison establishes the tested filter behavior on SQLite only. It does not exercise the six enterprise scenarios under EF Core 9 or earlier-version PostgreSQL behavior.

## Failures, unverified paths and reproduction

There were no unexpected compilation or scenario failures in these independent runs. The current reruns required no MSBuild fallback; earlier runs had server connection timeouts with successful in-process fallback. Deliberately broken implementations and injected failures were reproduced and then checked against corrected behavior. The final unmodified run asserted actual CHECK/FK provider codes. An earlier-source supplementary temporary-copy run added exception logging, confirming SQLite's `UNIQUE constraint failed: ReservationClaims.RequestId` and PostgreSQL's `23505` for `PK_ReservationClaims`; that instrumentation did not change repository code. The rerun does not print duplicate exception details; it verifies replay outcomes at both stock levels. The usual successful-command logger does not print failed SQL or duplicate exception details. Native database-generated concurrency tokens, parallel contention, alternate isolation levels, retry behavior, deployment compatibility beyond the simulated writer overlap, and recovery operations remain unverified here.

From the repository root, capture complete fresh output outside the distributable plugin:

```sh
bash plugins/persistence/skills/efcore-data-access/examples/run.sh both > /tmp/efcore-provider-verification.log 2>&1
bash plugins/persistence/skills/efcore-data-access/examples/versions/run.sh > /tmp/efcore-version-verification.log 2>&1
```

Use `sqlite` or `postgres` instead of `both` to isolate a provider. Prerequisites are a compatible .NET SDK, package restore access/cache, and Docker for PostgreSQL. The script's default also runs both. Source and package changes, engine/image changes and machine load can change SQL, plans and timings; preserve the fresh output when reproducing results.
