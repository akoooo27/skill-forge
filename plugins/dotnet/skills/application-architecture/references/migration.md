# Simplify and migrate without losing behavior

**Direct support** [B2] [B4] [B6] [F4] [V2]. An intermediate layer can propagate change. Incremental replacement allows comparison, but separating storage changes joins, constraints and transaction costs. The following sequence is a **derived application** inside one app.

For one local, behavior-preserving edit, a characterization test, direct replacement and removal of the old code may suffice. Use deployment stages only where there are live consumers, persistent state or external consequences to protect. First establish whether the requested behavior even changes stored data. If the current representation suffices, omit the data conversion and defer unrelated infrastructure work.

1. Check feasibility against the stated team size and time available. Identify who keeps the existing path running while others build and test its replacement. Choose a measured friction point. Trace a representative edit, count the projects or owners needed and record the before graph. Capture public behavior, durable state, event order where required, failure responses, timing and permission checks. Identify jobs, imports and legacy clients.
2. Characterize success, rejection, conflicting writes and repeat calls when relevant. Add an operation alongside the old entry. Preserve the existing caller contract. Route the old entry to the new decision or compare pure outputs against recorded inputs. Never shadow an irreversible effect by executing it twice.
3. Move one path and run the same checks. For storage changes, introduce a compatible shape. Start capturing edits and deletes at the current authority before copying. Backfill resumably, replay changes by version and reject stale copies. Alternatively, plan a write pause if its duration is acceptable. Preserve one authoritative writer, including background jobs. Fence or drain old writers before switching. Check counts **and** identities, amounts, versions and outstanding work. Compare observable latency and freshness to the agreed bounds. An unexplained difference stops rollout.
4. Compare behavior and dependency graphs at each step. Before cutover the old path can resume if it still understands all writes. After incompatible writes or external effects, block only the obsolete writer or unsafe dispatcher. Keep the active authority serving the promised operations while reconciling or repairing forward. Restoring old code cannot undo an issued payment. Identify the owner and last reversible step.
5. Remove old paths, flags, mappings and grants after consumers and in-flight work clear the compatibility window. Recheck CI and one release path. For each improvement measure give a baseline or target, cadence, owner and stop threshold. Report the reduction, new costs and remaining hazards. [Depot](examples/Depot/Guide.md) keeps the intermediate step executable.

### Retiring a dependency

A wrapper cannot make a binary run on an incompatible runtime. Prove a supported replacement early. If an old host must remain temporarily, specify the smallest process boundary, such as a versioned request over local IPC. Budget its deployment and failure handling. Assign an owner and remove it after the replacement passes contract checks and old traffic has drained.

When collapsing a call chain, test a failing subscriber as well as a failing store. Who sees the exception, what rolls back, and which observers could already have changed state? Preserve those answers unless a behavior change is explicitly approved.

### Continuous updates through a cutover

When writes must stay available, name the accepting endpoint, commit authority and read source **before, during and after** the switch, including recovery. Check the required visibility bound at each stage. A lag measurement before switching proves nothing about subsequent writes.

For example, keep both client versions behind a compatible route. Commit at one authority and serve both reads there. Transfer ownership by changing the route with an epoch that invalidates stale writers. Retry work rejected at the old epoch against the new owner with the same operation identity. Only hand off if all accepted writes through the cutover point are accounted for. If this cannot be established while accepting updates, defer transfer and leave the current owner active.

If a release fails after cutover, route the old interface to the new authority until a reverse handoff can be proven safe. Durable buffering is appropriate only if the acknowledgment and read guarantees allow it. Hold the minimum overlap even if adoption is early. Record client versions, failed writes, mismatches and read-after-write delay. Give separate gates for ownership and downstream delivery.

Check the reader's consistency unit. If a whole collection must remain usable at its prior revision, row-by-row upserts can expose a mixed version. Consider staging one partition at a time, validating it, then publishing by switching a version pointer in one transaction. Keep the old version until active reads finish. Budget peak scratch, log and index space for that partition. Where a whole copy cannot fit, consider a versioned delta and a single published watermark.

### Move an external effect

For **each** destination record how pending work survives a crash before the first send. An idempotency key controls duplicates but cannot regenerate lost input. For a batch feed, persist the selected range or immutable payload, route and retry key before dispatch. Keep a receipt or an unresolved obligation per destination. Replay one failed output without repeating the others.

Separately control who **creates** work and who may **execute** it. Updating every process to compatible code alone leaves both paths callable. For example, replacing an inline dispatch with a worker can use this sequence.

1. Deploy a compatible release with the old sender still authoritative. Keep new delivery disabled. If shadow records exist, mark them ineligible for dispatch. Reconcile old failures and uncertain outcomes.
2. Drain incompatible instances. At acceptance, durably select a route for each operation. For new work choose the pending record **instead of** invoking the old sender. Commit that record with the business change. Preserve the route on retries. A single atomic switch with a short intake pause is another option if the business permits it.
3. Prove exclusive routing before enabling dispatch. Account for all older attempts, including in-flight calls. An inbox cannot deduplicate effects made independently by the old sender. Stop on an unowned operation or one eligible for both paths.
4. Check for repeated failures, isolate poison work with visible ownership and replay only under the delivery contract. On rollback preserve previously assigned routes and outstanding work. Retire the old entry only after zero calls, retries and unresolved claims over a representative operating cycle.

### Contradictory history

Before converting disputed records, agree with the business owner which history can settle each field. Propose a provisional precedence rule and identify who must confirm it. For example, prefer a verified customer decision over an inferred default. A newer import timestamp may represent an older decision. Quarantine unresolved conflicts and keep the original evidence. Record old and proposed values, authoritative evidence, reason, reviewer, time and input revision for each correction. Apply only if the revision still matches. Compare the downstream report or action on a small reviewed batch before expanding. Stop on unexplained changes.

### Two common traps

Keep an existing decorator that performs a required effect. A single implementation says nothing about the value of its behavior. If removal is necessary, specify exactly which retained call performs that effect, under which transaction and for which callers. Prove the original and replacement each produce it once on success and leave the same state on failure.

For a live data conversion, consider copying rows in restartable batches with a source version. Reject older copies on conflict, catch up on edits and deletes, then fence stale writers and compare again before switching readers. If a value cannot be derived unambiguously, keep the original and flag it for repair. A background sender needs its own fence. Stop new claims by obsolete workers, account for work already claimed and reconcile uncertain external outcomes before allowing a replacement to send. A database lock cannot retract an in-flight call.

| Symptom | Inspect before removing | Smallest useful change |
|---|---|---|
| An interface per class or projects that always change together | Provider replacement, plugin loading, release boundaries, external callers, visibility and test seams | Inline one redundant hop or merge projects while retaining a meaningful port and testing the resulting dependency. |
| Controller → service → generic repository forwards arguments | Transaction, authorization, logging, filters, scoped lifetime and exception mapping in decorators or registrations | Move any real responsibility to the retained operation. Remove the forwarding method and registration together. |
| Entity rules scattered through controllers and persistence | Which callers bypass validation, which constraints protect concurrent writes | Centralize the transition and keep required database enforcement. Route batch and HTTP through the same decision. |
| Shared project attracts unrelated packages | Actual imports and conflicting meanings, including serialized contracts | Move one feature-specific type home. Translate at the boundary, then remove the old reference. |
| Queue for an immediate local answer | Does delay enable recovery, buffering, isolation or another consumer? | Drain in-flight messages before switching to a direct call. Preserve dedupe for late deliveries. |

If the measured edit is already local, checks catch forbidden changes and no requirement is blocked, keep the design. State a trigger for revisiting it.
