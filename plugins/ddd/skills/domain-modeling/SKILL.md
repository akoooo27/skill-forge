---
name: domain-modeling
description: Use for business decisions and behavior. Discover conflicting terms and ownership, design or review rules, and implement or refactor the code that enforces them. Includes competing claims, repeat requests after an uncertain outcome and rule reviews that also need tests. Covers bounded contexts, aggregates and value objects from Vlad Khononov's Learning Domain-Driven Design. Skip tasks limited to data formats, API contracts, infrastructure, test writing or pattern choice.
---

# Domain modeling

Start with the requested outcome. Separate stated rules, observations and proposals. Keep known requirements fixed. An example settles only that combination of facts.

1. **Rule to code.** For each operation state what permits it and what changes. Enforce stated permissions with trusted identity. Show the condition on each competing write. Lock before deciding or check every mutable input at the write, including ownership, time and revision.
2. **Code to rule.** Trace every restriction to a stated rule or necessary consequence. Delete speculative conditions and workflows, even in a closing caveat. If a decision lies outside the task, leave it out.
3. **Mechanism to risk.** Use existing guarantees. Drop state, screens and coordination that protect no requirement. Count interchangeable units together. Stop at one sufficient solution.

- **Discover** disputed meanings. Name each decision and owner. Ask for missing evidence from its source. Walk a dated sequence through rival interpretations and show the different outcomes. What can be recorded now? What decision must wait? Ask only questions that change the answer.
- **Design** around the unit of work and its exact key. Ordinary edits can use existing access checks, fields, validation and a direct update. For display try a query or function without new writes.
- **Implement** through the real entry points. Check the diff and run the changed path. With only a scenario, give concrete pseudocode and a test. Identify unrun checks.
- **Review** without editing unless asked. Rank by harm. Locate the exact expression. Show the violating sequence, effect, smallest fix and check. For an outbox trace the actual retry query. If the sender marks a row sending and the query requires ready, a crash strands it. Never claim eventual delivery or a duplicate without showing what selects that row again. Recognize sound choices.
- **Refactor** one decision at a time. Preserve thresholds, errors, return values and stored effects. Read changing inputs once per decision. Pass the same captured time and facts to the rule and the write. Reload for the next call.

Use only relevant checks. Derive one valid edge and the closest violation from the exact predicate. Check arithmetic, response and stored effects. Stop when the requested behavior is covered.

| Risk | Deciding check |
|---|---|
| [Unclear rules](references/discovery.md) | Compare ordinary events alone, the same facts plus an override and a later event after the override. Agreement on the first case settles neither of the others. Keep independent reasons separate. Show a proposed outcome for each open case. Ask who can authorize or reverse the exception, its scope, evidence and expiry. |
| [Conflicting language](references/strategy.md) | Trace meanings and IDs from supplier to consumer. Separate occurrences from reports. Distinguish investment, decision ownership and deployment. Mark assumed dependencies. |
| [Recurring work](references/modeling.md) | Separate a continuing identity from a replaceable label, an occurrence and its reports. Retain historical values. Never infer identity from a reused label. Different occurrences can coexist. Repeated reports of one find the same work. |
| [Effective dates](references/modeling.md) | For rights lookups return none before the original start. Apply authorized terms effective at the occurrence. Compare effective dates to their own authorizations. Under [start, end), start qualifies and end does not. Adjacent periods do not overlap but give continuous coverage. |
| [Quantities](references/modeling.md) | Validate type, allowed units, sign and bounds. Convert the smallest permitted increment exactly before choosing precision. Round only as specified. |
| [Incomplete evidence](references/modeling.md) | Derive expected groups and exact boundaries from authoritative history. For a rule over a sequence check each adjacent pair, even if endpoints agree. Try a missing boundary, an absent group and a bad middle value. |
| [Excess structure](references/choices.md) | Can a constraint or transaction script do it? |
| [Invalid state](references/modeling.md) | Use validated construction and get-only values to block invalid copies. Copy mutable inputs and return immutable snapshots including children. Align equality and hashing. Test equivalent and distinct values in a set and unchanged state after rejection. |
| [Approval](references/modeling.md) | When edits invalidate approval, atomically match the reviewed revision. Recheck at use. Try edits before and after approval through different writers. |
| [Competing claims](references/consistency.md) | Different requests, same limit. A transaction alone lets two readers both see room. Choose a concrete guard shared by every writer. For one active record use a unique key scoped to active rows. For counts use a conditional update or lock a stable common row before reading. Bind SQL parameters. Test both winning orders. |
| [Release](references/consistency.md) | Scope uniqueness to active allocations. After reuse by the same owner, try a delayed command against the old claim. Match the exact claim ID on every transition. Check trusted time after waiting. Release once. On moves exclude only the original. |
| [Retries](references/consistency.md) | Same request, ample capacity. First claim the scoped ID in the transaction. Copies wait. Reject changed intent including target. Replay a recorded result. Only a new ID reaches the decision. Commit changes with the promised outcome, including refusals and results reused by other IDs when repeatable. Roll back both on storage faults. |
| [External effects](references/consistency.md) | Commit delivery intent with local changes. Test rollback, a crash after commit and a lost acknowledgment. Show the persisted state and whether recovery selects it. |
| [Completion](references/consistency.md) | Accepted for processing can still fail. Await authoritative evidence of the promised effect. Guard each concurrent update on still being unresolved. A timeout cannot overwrite a final result. |
| [Unknown outcome](references/consistency.md) | For a hard duplicate ban and expiring keys, atomically change ready to attempted and commit before sending. Only the winner sends. After a crash or timeout reconcile without resending. Even an immediate retry could arrive after expiry. Count unresolved amounts against limits. Require proof of no past or possible late effect before release or reissue, even manually. With permanent deduplication reuse key and payload. |
| [Migration](references/change.md) | For historical explanations save the actual inputs, immutable terms or version, result and reason together. Recalculating with corrected inputs leaves the original intact. Migrate from verified facts. Label gaps. Compare before switching all writers. Permit effects from one path only. |
| [C# or EF Core](references/stacks/dotnet.md) | Distinguish changing an instance from creating an invalid copy. Check equality, hashing and rehydration. Includes runnable C#. |

Khononov’s aggregate pattern commits one aggregate instance per transaction [K13]. Label engineering alternatives. See the [source map](references/source-map.md) and [qualifications](references/beyond-the-books.md).

Optional neighbors cover topology (architecture/system-design), pattern mechanics (design/nesteruk-patterns), tests (testing/khorikov-testing) and wire contracts (api/geewax-api-design).
