# Can this change preserve existing data and live clients?

## Can each client actually issue its next statement? [A18, B19]

Before approval, pair **one schema stage × one binary × one statement**. Include rollback, jobs and transitional clients. Write down the required insert fields minus those actually supplied. Any leftover field blocks release. Compare returned and expected types even when the values would fit. A proposed compatibility build needs a concrete mapping and deployment step. For widening, separate the point where old commands cannot read the new type from the first stored value outside the old range. A conservative rollback deadline can precede actual data incompatibility.

The original [stage checker](check_stage.py) challenges direct mappings with set differences. Run it from the skill directory. This intentionally failing example omits a still-required field.

```sh
python3 references/check_stage.py --columns 'old new' --requires 'old new' --ready new --read new --insert new
```

Use simple synthetic aliases. Include type in the alias when it matters. List only fields the statement must supply under `--requires`, and fields verified current for this reader under `--ready`. Use `''` for an empty set, omit inapplicable operations, and repeat for each actual SQL shape. Use `--update` for update field references. A pass checks declared sets only. Test real conversions, constraints, defaults, synchronization and races separately.

## Replacing a required column under continuous writes?

For two physical columns, separate these releases. This original exercise assumes mutable data, no mirroring by the store and no default on the old column [A18, B19]. The [lab](../examples/Evolution.cs) exercises only part of this sequence. Keep each intermediate schema writable through the rollback window.

| Stage | Read and write behavior | Stop condition |
|---|---|---|
| Add nullable replacement | Original clients still use the old value. An intermediate client reads **old** and writes both together. | Choosing a non-null new value first can return stale data after an old-only edit. |
| Retire original writers and their rollback window | Drain in-flight old writes. With only paired writers, copy old to new including populated differences. Test that a concurrent edit cannot be overwritten by a stale batch. Require verified parity **before** the first new read. | Any old-only writer can still return, or any values differ. |
| Switch readers | Read new and still write both. Verify old and new consumers through this release's rollback window. | A writer starts omitting the old required column. |
| Change constraints while writing both | Once no reader or rollback needs old values, prove each applicable replacement constraint first, including uniqueness where required. Make old nullable and handle incompatible indexes separately while every writer still supplies both. | Old-only writers can return or current clients cannot handle that schema. |
| Deploy new-only clients | Rehearse **two different inserts** omitting old. Complete rollout. Retire the last dual writer and its rollback window. | The old constraint rejects either insert, or a returning reader could see stale data. |
| Remove old | Drop only after no active or rollback SQL mentions it. | Any such read, insert or update would now fail. |

Before switching readers, try rolling one writer back. If it can silently invalidate verified data, wait for its rollback window to close or demonstrate continuing synchronization. If a stage cannot coexist, hold it.

**Does omission actually work?** Inspect existing unique indexes and their filters. A nullable column alone says nothing about repeated missing keys. Smith describes the SQL Server provider’s nullable unique-index filter [B12]. Verify actual DDL on the upgraded database, especially for indexes that predate the change. Test two omissions in the same uniqueness scope, a duplicate real key and, for scoped uniqueness, reuse in another scope.

## Who owns the schema? [A02, A03, B17, B18]

- **Database-led.** Inventory tables, views, keys, defaults and consumers. Scaffold a relevant slice into a clean location with the real provider and compare it to existing mappings. Protect extensions and customized files from forced overwrite. Coordinate DDL with its owner. Test representative reads and an authorized write on a disposable copy.
- **Application-led.** Identify the startup project, target project, context, provider, last applied migration and snapshot. Review a new migration *and* snapshot diff. The model comparison does not inspect the live schema. An empty migration cannot rule out drift.
- **Existing database under new management.** Compare all relevant instances with the intended baseline first. Gorman's empty Up/Down baseline retains a snapshot while assuming the schema already exists. It cannot bootstrap a fresh database by itself. Preserve a creation path. Stop if environments differ or another owner also changes the schema.

## Review the operations, then the SQL [A15, A18, B17, B18, B19]

Use the project's tooling in a working copy. For example, adapt `dotnet ef migrations add <name> --project <data> --startup-project <app> --context <context>` and `dotnet ef migrations script <from> <to>` with matching selectors. Confirm versions and context selection before generating anything. When editing an unapplied scaffold, start with the actual migration file and its companion metadata. Keep its identity, context association and target model intact unless those are themselves the defect. Change only the necessary operations. Verify that the project still discovers the intended step and the expected history entry appears on a populated rehearsal. Inspect Up, Down, SQL, snapshot and seed changes for each provider. Check what survives a rename before adding an index or constraint a second time. History describes recorded steps. Compare actual objects and data independently.

| Diff | Decision and decisive check |
|---|---|
| Drop old column and add similar column | Establish intent. For a pure rename with coordinated clients consider RenameColumn. Verify key-to-value preservation and generated SQL. A rename still breaks clients using the old name. |
| New required data, narrower type or split field | Count nulls, too-long values and ambiguous conversions. Agree on transformation and rejected rows. Avoid inventing business values to satisfy a constraint. Rehearse on populated data, including extreme inputs. |
| Changed seed keys, defaults, FK or uniqueness | Inspect unexpected delete/reinsert, actual database defaults, duplicate groups, orphans and cascade effects. With EF10 SQL Server, enabling broad default constraint naming can produce many renames. Review that scope explicitly. [A19] |
| Several engines, views or procedures | Verify SQL for each. Consider separate migrations or provider branches. Check referenced scripts are available and the actual object exists. Mapping a view alone is insufficient. [A06] |

## When old and new versions overlap [A18, B19]

**Choose one physical path.** For a name-only change, test whether the new property can still map to the old column [B10]. A coordinated rename can then wait for a window when every incompatible command has drained and the replacement mappings can take over together. Check dependent objects, snapshots, generated SQL and reversal before resuming. If using two columns instead, never rename onto an occupied name. Show exactly where the authoritative values and constraints will survive.

**If relying on synchronization**, trace a same-value edit that changes another field. Compare actual SQL column lists across clients, including unchanged properties that EF may omit [B24]. Could the same statement select conflicting synchronization rules? Test multiple rows, clears and overlapping edits. For an online copy, show how a late edit to *any* part of the state invalidates a stale batch, or complete that copy before such edits become possible. An unchanged source value alone cannot prove a companion field is unchanged.

For each stage and rollback, pair **which binaries can write** with **what enforces each condition**. Distinguish application validation from storage constraints [A05, B23]. List values each writer may submit separately from values it must read. Test that a new input path rejects an old-only value even when that value must remain readable. Try an old insert immediately after rollback. If it bypasses a new rule, hold that path until enforcement covers it or reject that rollback. An older binary cannot enforce a new application convention by itself.

1. **Expand.** Add a compatible shape, often a nullable column. Exercise reads, inserts and updates from each active version at every stage. A new insert must still satisfy old required columns. Inventory other writers, reporting and exports. For generated keys, check what is available before each insert. [B20]
2. **Transition.** Define which value is authoritative in each phase. Make the new reader tolerate unfilled values. Exercise an old write during the copy and a new edit before a restart. For old-only, new-only and conflicting writes, specify which value wins. Distinguish omitted input from a stored default. If writers can diverge, resolve how to maintain or reconcile both representations before switching. Delay a new reader without a fallback until its data is complete. Stop if data is stale, ambiguous or unaccounted for.
3. **Verify before switching.** Compare both directions. Reassign or clear an old value after the initial copy. Can the replacement still expose a removed association? A fill of missing rows alone leaves stale entries. Check keys and values, counts, nulls, constraints, history and both application paths. A clean scan expires with the next incompatible write. Account for in-flight work, repeat reconciliation after the last old write and again after any client rollback. If several writes must succeed together, show their shared transaction and test failure between writes. [B23] Test competing inserts separately. Rehearse interruption before and after a batch commits, a stale copy racing a live edit, and rollback to the previous client. History-aware scripts can skip a recorded step even when the intended data outcome is missing. Inspect the failure point and actual state before any rerun. Do not blindly remove history.
4. **Contract.** Fence off values an older client cannot represent until every permitted rollback understands them. Only after incompatible clients are retired, data reconciled and recovery rehearsed should narrowing, required enforcement or removal proceed. Verify each final constraint with a violating write. A unique value rule and a required value rule need separate checks. [B12, A05] Down can recreate a column without restoring its contents. Identify preserved data, restore implications for intervening writes and a forward repair before destructive work.

Return a go/hold decision per stage. Do not resume a write path before its preconditions hold. Name the evidence that deferred work completed. See the [interrupted migration](../examples/Evolution.cs) for a late edit, stale fallback and reconciliation.
