---
name: efcore-data-access
description: Design, implement, review, optimize and refactor data access with Entity Framework Core. Map domain models, diagnose inefficient queries, enforce data integrity, handle concurrency and transactions, and evolve database schemas safely. Ground recommendations in the project's EF Core version, database provider, generated SQL and observable behavior.
---

# EF Core data access

Identify the caller’s observable result and the storage invariant, including failures.

## Start from the project

1. **List the directory without filters.** Read supplied evidence, including plain text and traces. Read-only tasks permit inspection. Follow [discovery](references/discovery.md) for instructions, resolved EF and provider packages, engine, compatibility, mappings, lifetime, history and tests. Ask only for missing facts that affect the decision.
2. Trace actual inputs, commands, saves and every exit. Compare old and proposed results row by row. Check calculations mechanically. For time windows try the [range checker](references/check_ranges.py) on synthetic data.
3. Distinguish project facts, observations and testable hypotheses. Cite [book IDs](references/source-map.md) only for the exact mechanism supported. Put provider evidence and original designs in separate sentences without book tags. State [gaps](references/source-coverage.md).

## Choose the work

Open only the relevant guides. Combine modes as needed. Challenge proposed fixes with a counterexample.

| Request | Work and deliverable |
|---|---|
| Design | Use ownership, keys and access patterns to choose [mapping](references/modeling.md) and [boundaries](references/architecture.md). Show one write and read, the enforcing constraint, a rejected alternative and a falsifying test. |
| Implement | Patch the requested files and tests. Change the model, [read](references/queries.md) or [write](references/writes.md) path. Build and run. Report files, verified behavior and any deployment dependency. |
| Review | Stay read-only unless asked to edit. Lead with severity, location, failing input or race, consequence, smallest fix and regression check. If sound, say so and identify residual risk. |
| Diagnose | Compare tracked state, executed command and fresh database read. Use [writes](references/writes.md) or [competing operations](references/conflicts.md). Identify the next discriminating check. |
| Optimize | Follow [query shape](references/queries.md) into [SQL and plans](references/performance.md). Preserve results first. Report before/after work under comparable conditions, costs shifted to writes and uncertainty. |
| Refactor | Use [architecture](references/architecture.md) to remove demonstrated friction. Compare behavior and failures before and after. Keep a sound implementation when change brings no required benefit. |
| Evolve schema | Compare model, history and populated data. Follow [migrations](references/migrations.md). Show each stage’s reads, writes, constraints, rollback target and go/hold decision. |
| Explain | Give the mechanism, trade-off, source ID, version limit and one concrete check. Stay focused. |

## Try to break the proposed answer

Apply only the relevant checks. Trace the **actual patch or pseudocode**, including omitted fields and failure returns. Preserve working behavior and migration metadata.

- **Schema overlap.** Can a mapping alone defer physical change? Try an old edit or deletion *after* the copy. Drain or capture late writes and reconcile before switching readers. Run the [stage checker](references/check_stage.py) on old, new and rollback statements. Can the rollback client represent the first new value?
- **Replay.** Follow the [complete attempt](references/conflicts.md) from fresh context to commit. On **any** losing guard or key collision check for the same committed intent after disposal. Trace a business rejection through the outer caller. Only confirmed success may trigger effects. Who initiates delivery if execution stops just after commit?
- **Results.** Preserve tenant scope, ordering, ties and missing rows. Reproduce supplied inputs and timing. Adapt synchronization if the fix introduces blocking.
- **Evidence.** Run the smallest decisive [test](references/verification.md). Report input, expected result, commands, failures, observed state and unrun checks. Index use needs a plan, speedup needs measurements, conflict resolution needs competing operations and upgrades need populated rehearsal.

Use only disposable databases for experiments. Never expose secrets or customer values. Stop at review when authority is unclear. Optional [runnable examples](examples/README.md) demonstrate failures and repairs on [tested providers](examples/providers.md).
