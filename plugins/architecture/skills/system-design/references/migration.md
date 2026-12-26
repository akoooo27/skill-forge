# What changes hands?

Name the problem and baseline. If change contention is the issue, try clearer ownership, restricted writes or build isolation before adding a deployment [BM6] [BM17] [BM32]. Pick a small capability with a visible payoff. Keep the transaction enforcing its rule intact.

## If only the inputs or rules change

Run one real decision both ways. Propose which inputs qualify, when they apply, the receipt cutoff and a fallback for conflicting or missing evidence. Get approval before live use. Retain the inputs and rule version actually used.

Compare individual outcomes and totals. Investigate whether timing, policy or an old defect explains differences. Replay a late correction against the retained history. Recompute affected decisions and downstream effects. Link authorized repairs to the original. Reverting the rule only changes future decisions.

## If responsibility moves

Code-first can test a boundary behind an interface. Data-first exposes hidden writers, transactions and reports [BM7] [BM8]. For each risky step, name an owner, observation window, pass condition and stop action. Adapt these stages to the change [BM19].

| Step | Evidence to proceed | Stop action |
|---|---|---|
| Map | Inventory readers, writers, exports, jobs, old clients, retained messages and restores. Baseline correctness, latency, errors and cost through peak. | Resolve unknown writers. |
| Expand | Test old and new binaries with both schema and contract versions. Route behind a switch. Keep the old authority. | Disable new behavior. Retain compatible additions. |
| Copy | Tie a consistent snapshot to a change position. Replay changes including deletes. Throttle and checkpoint. Guard by version against stale overwrites. | Pause on saturation or lag. Resume from checkpoint or rebuild. |
| Pilot | Compare keys, totals, permissions and samples at a common watermark without external effects. Try a representative cohort. | Stop on unexplained divergence or missed targets. Route reads back only if current. |
| Transfer | Drain or gate writers, fence the previous owner, catch up and reconcile. Switch routing and grants to one authority per key. Preserve retry IDs. | Before any new commit, verify fencing and restore old routing. Afterward use the recovery path below. |
| Retire | Expand through peak and recovery tests. Verify backups and zero old use through the client, job and replay horizon. | Keep compatibility and required evidence until sign-off. |

## After the first irreversible effect

A flag change can discard writes or repeat effects. To reverse, fence the new writer, replay changes back in order without loops, reconcile identities and semantics, then re-enable the old writer. Prove this path before transfer. If translation loses information, freeze affected mutations and repair forward within an agreed window. Reconcile external effects separately.

Remove old grants, paths and temporary capacity. Honor retention and deletion rules. Retest the original goal [BM33], such as independent release and restore. See [consistency](data.md) and [recovery](resilience.md).
