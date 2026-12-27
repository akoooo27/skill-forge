# Review evidence and enforce a boundary

**Direct support** [F5] [F7] [G6] [B9]. Objective checks can protect selected properties. The supplied repository contains a test whose name and assertion differ. Read the assertion and its inputs.

## Derived review procedure

For review only, leave files unchanged. For a supplied patch, number the diff itself and cite the added statement by diff path and line, with the target file and symbol. If using target line numbers, count context and additions from the new hunk start. Skip deletions. Check that the cited range includes the offending operation. A pre-existing API can explain why new code breaks a rule without requiring an API redesign.

Use read-only inspection or a clean disposable copy for builds and generated files. Establish the base revision, changed lines and stated rules. Check Markdown ownership notes and ADRs alongside code. Match each rule to the projects and runtime actions it actually governs before judging an exception. Trace the changed operation through DI registration, handlers, data access, jobs and any direct SQL. Check who owns the state and when a result becomes visible. Compare a counterexample against the actual transaction, permissions and caller. A reference in the composition root can be intentional. A controller returning a DTO or a simple query bypassing a write aggregate is not itself a breach.

When reviewing project responsibilities, show the [current dependency graph](edges.md#inspect-an-existing-design) before proposing edits. For each changed type distinguish declaration, implementation and registration. Separate removing an offending reference from building a new guard. In a narrow review, verify the fix by re-evaluating the existing graph and stop there unless enforcement is requested. Moving a misplaced interface can require only an import and reference change at its use sites. Look for existing implementations before recommending work on adapters. Leave an unobserved implementation out of the repair.

Check whether the proposed code is executable. For an invalid program, report the build defect first. Analyze any further runtime risk conditionally, stating what repair would make that path reachable. Compare the lifetimes of scoped state, singleton gates and the actual transaction. A lock around one step may leave the prior read and external call exposed.

For a worker or request handler, list the obligations acquired on entry. Trace every exit, including missing state, completed replays, cancellation and thrown exceptions. Check which writes survive, who owns the next attempt and how claims, resources and messages are released. Distinguish a terminal no-op from a transient absence. A duplicate attempt can be expected under the delivery contract. Trace how a receiver recognizes it, what is repeated and which effects are permitted. Include this as a nonissue when requested. Only demonstrated violations belong in the findings.

Check each early return after acquiring a resource against the corresponding release or transfer of responsibility. Split a combined guard into separate cases when the obligations may differ. Show one row per outcome for workers. Match the acquisition with its release even on a no-op. For example, an importer claims a batch and then notices it has already been processed. Skipping another import can be correct while abandoning the claim is still wrong.

When a lease can expire during the effect, compare its duration with the longest call. Renew or bound the lease to prevent overlap. Explain what happens on an unknown outcome. Preserve retries for at-least-once delivery when duplicates are acceptable, and identify the extra provider support needed to prevent duplicates. Require reconciliation before repeating only where the duplicate would be unacceptable.

For an exclusive claim, acquire it for the intended owner atomically and require a current owner token for finalization. Reject a mismatched claim without acting on someone else's behalf. Explain how the store routes it to the real owner or lets it expire. Consider an interrupted acquire whose outcome is unknown. Put cleanup around every subsequent operation, including the first read, with its own bounded opportunity to complete on cancellation. A lost reply from completion calls for reconciliation, not a blind reversal. Surface acquisition failures separately from idle polling.

In C#, evaluate the last reachable iteration explicitly. If a `catch` filter is false, handler search continues. Without an enclosing match, an awaited operation exposes the failure to the caller. A `finally` can still release a lease. Follow the exception to the enclosing handler before claiming that work was discarded or marked successful. If the caller is missing, report the observable exit and the policy it needs. Compute the total delay from reachable waits. Four calls with waits of one, two and four seconds use seven seconds plus request times. Compare this with the full outage and the recovery deadline. What owns the task after the last call fails? A retention window that covers the stated retry period becomes a concern only if recovery can extend beyond it or the start times differ.

| Exit | Obligation | Check |
|---|---|---|
| No work acquired | None | Idle polling causes no mutation. |
| Already complete | Retire or acknowledge this delivery, safely repeatable | Deliver the same item after a lost acknowledgement. It leaves the queue without repeating the effect. |
| Prerequisite missing | Decide whether to wait or reject under the contract | A late prerequisite can recover. A terminal rejection cannot retry forever. |
| Effect recorded, release interrupted | Finish this delivery even if the next attempt skips the business action | Crash immediately after the local commit. Redelivery releases the outstanding work. |
| Effect uncertain | Reconcile or safely repeat before finalizing | Interrupt after acceptance and before the local mark. Compare actual business effects with what the contract permits. |

A constrained patch may only be able to restore the previous working path. Explain which existing risks require separate work. Never assume a new store, schema or provider guarantee as part of a fix when it is unavailable.

For a solution review, make a short ledger with one row per edge. Include source project, target, file and line, direct or imported origin, condition, runtime use and the local rule. Keep file names attached when inspecting adjacent XML. An evaluated item tells you where the reference is defined. The import chain tells you how it got there. Those can be different files.

For a trusted checkout with Python 3, use the bundled [project inspector](../scripts/project_edges.py) from the repository root. Supply its actual path and the projects in scope.

```sh
python3 "$SKILL_DIR/scripts/project_edges.py" src/*/*.csproj --configuration Release
```

Repeat for relevant configurations and use `--framework` for each target if needed. Under each project, `imports` shows literal declarations in its XML, including conditional ones. Only `references` reports evaluated items and their defining files. Follow indirect imports separately. Never infer the active chain from the declarations alone. If Python is unavailable, run `dotnet msbuild path/to/Project.csproj -getItem:ProjectReference` under the relevant configuration and target framework. Pair each item's `Identity` and `DefiningProjectFullPath` with the condition on the defining element. Trace the corresponding `Import` back to the project, including SDK defaults where relevant. A common props file may only set defaults. If you suspect a conflicting import, inspect the preprocessed project with `-preprocess` in a disposable copy. A failed tool command leaves the question open. Cross-check manually against the individual files with filenames visible. If an adapter is forbidden, trace both the reference and any concrete type use that removing it would break.

When a repository and its persistence context both appear, identify which code now knows about storage and who may commit the work. Check whether bypassing a port changes transaction ownership. For a database write, check what the context already tracks by key. Attaching a second object with that key may fail before any update. Independently, forcing even the tracked instance into a modified state may write stale columns that normal change detection would have left alone. Trace the properties actually sent and the predicate used. For two concurrent scopes, interleave reads, effects and both writes, including a repair that merely restores compilation. A lock around the writes cannot refresh the second scope’s stale view. Check whether saving stages writes in an outer transaction. Trace notification timing against the final commit and rollback.

For a claimed state leak, inspect the concrete returned type and how it was constructed. A C# local assigned a class instance still points at that instance. A read-only property can expose a mutable object, and even a fresh record can share nested collections. A projection into independent immutable values is different. Trace one input from the pre-change state to the actual post-change state. Check the claimed outcome against the code, including aliasing, exception paths and commit. Write the finding title from that observed result. If the title says the operation has no effect but the example shows a state change, resolve the contradiction before reporting. Cite a diff hunk or count the resulting lines instead of guessing a line in a patch.

Lead with loss, duplicate effects or broken invariants, then significant dependency leaks and change cost. Calibrate likelihood against reachable inputs. Trace both sides of each port. If a handler bypasses the abstraction, identify what ownership or behavior is lost, and show which object should perform that step instead. For each finding supply `path:line`, concrete sequence, consequence, smallest correction and a discriminating test. Identify pre-existing issues separately. If only uncertainty remains, name the missing evidence and conditional risk. Return no findings when appropriate.

### Compare access paths

When data is partitioned by owner, trace a read, a write and any scheduled or bulk operation. Identify who authorizes the requested partition in each path. Pass an explicit validated scope into a common query or store operation. A job needs a trusted assignment independent of any request. Verify that an unscoped call fails closed and that the same visibility rules apply wherever required.

Check existing rows before adding constraints. For example, a required owner key and a foreign key to a valid owner can prevent missing or unknown owners. Limit constraints to relationships present in the model. A valid reference cannot prove that an existing owner was assigned correctly. Compare with authoritative history and investigate unresolved records before enabling access.

### When a static gate surrounds a scoped write

Name the scope of the gate and of each tracked instance. A static field in an ordinary service can be shared across request scopes in a process while their contexts are distinct. Other processes have independent gates. Walk the second save to its final value. For example, two scopes read the same revision and produce different external receipts. If both updates filter only on row ID, the second can replace the first receipt even when the saves are serialized. Show which predicate would reject the stale write and which earlier external effects would still survive.

## Match the check to the rule

When assessing an existing dependency check, distinguish a **one-time investigation** from a permanent enforcement mechanism. Evaluate only the relevant project and configuration combinations, once per combination. Narrow extra queries to unresolved imports or exceptions. A request for evidence can be satisfied by showing the actual edge and its defining file.

For module interactions, choose at most one check per independent failure. For example, catch a forbidden dependency in the build and exercise the business outcome through the permitted public API. Do not also assert the precise internal call sequence unless that sequence itself is part of the contract. Before proposing another guard give an example that would pass the existing checks and still violate a stated rule.

| Constraint | Evidence and deliberate violation | Blind spot |
|---|---|---|
| No direct reference from A to B | Inspect evaluated project references for each relevant target. Add an unused forbidden reference. For cycles, traverse directed edges and report the returning path. | Runtime lookup, referenced binaries and SQL can bypass project checks. |
| Core does not use the provider | Inspect compiled references or type dependencies. Add a real provider call in a decision. | Unused project edges may vanish from compiled metadata. Reflection can hide a runtime path. |
| Module exposes only its contract | Compare exported types with a reviewed allowlist. Make one private store public. Compile a foreign call to an internal member and require the expected access error. | A public method on an allowed type can leak data. Inspect signature and behavior too. |
| Features do not call sibling internals | Use file-local types for private helpers or check type dependencies across namespaces. Insert a call from a sibling. | A naming convention alone cannot prevent access. |
| Only the owner writes its tables | Exercise actual grants with the non-owner identity and attempt the forbidden write in an isolated database. Check migrations and maintenance jobs. | A clean assembly graph says nothing about database permissions. |
| Concurrent or replayed work has one effect | Synchronize two writers and restart after a commit before acknowledgement. Observe durable results. | Sequential fake calls cannot establish storage isolation. |

Use an existing analyzer or small test where practical. Keep checks narrow enough to explain what would break. Run on clean code first. Mutate one property in isolation, require the specific failure, discard the copy and repeat clean. A restore error or unrelated syntax error is inconclusive. A compiler diagnostic is valid when the compiler itself is the guard. See the [worked checks](../scripts/boundaries.py).
