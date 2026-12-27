# Follow the write to its observable outcome

**Direct support** [B3] [B6] [B7] [B8] [X2] [X3] [G2] [G3]. Group lifecycle decisions with state. Local transactions and sequences of separately committed changes have different failure semantics. Two readers can pass the same check. Repeating a message can repeat work.

## Derived choices for a use case

| Mechanism | When it earns its cost | Cost and simpler path |
|---|---|---|
| Application service or command handler | Several callers need one sequence of authorization, load, decision, persistence and follow-up. | An extra hop for a one-line call. Leave straightforward work in the owning operation. |
| Aggregate | Identity, lifecycle and related state must reject illegal transitions together. | Loading a large graph widens contention. Keep just the state the decision needs, or use one guarded update. |
| Domain service | A business calculation involving several facts has no natural state owner. Pass facts in and return a decision. | Another home to discover. Prefer a method on the owner or a local function when sufficient. |
| Repository | A meaningful load or conditional write must hide storage detail from policy. Specify conflicts and commit semantics. | Mapping and a second query vocabulary. Keep a concrete context or query when it already expresses the operation. |
| Separate commands and queries | Writes defend rules but reads need different projections or joins. | More shapes to maintain. Start with two methods on one store. Separate databases add synchronization and freshness obligations. |
| Domain event | Several local reactions follow the same fact. Decide which must succeed in the same transaction. | Control flow becomes indirect. Call one mandatory next step directly. Publish only committed facts externally. |

Make a single owner responsible for validating the request and committing the transition. Separate transport parsing from business acceptance. In a small synchronized operation, acquire the owner’s lock before the business validation and retain it through replay lookup, capacity checks, mutation and recording the result. Check every return path. Use one atomic storage decision when contention spans processes. Check the smallest and largest legal values, competing calls for one identity and competing calls with different identities. Look for old writers that now bypass the operation or silently reject every call.

For deferred revisions, decide whether a later version subsumes earlier ones. A full replacement can reject stale revisions under a version guard. A delta often needs its predecessor. Park a gap for replay or reconcile against the owner before applying later deltas. After an irreversible effect use a separately identified adjustment linked to the original. Test delivery out of order, duplication and restart while the adjustment is pending.

### Original workflow trace

For a limited workshop, seats must never go negative. Two entry points accepting the last seat must use the same owner. Translate inputs, check permission, then make the seat decrement conditional on the current remaining quantity. Save the booking and change in availability in one commit. Affected rows of zero mean rejection or a stale version. Roll back the whole change on booking failure. A prior read for a friendly error cannot be the final guard. A transaction around two ordinary reads alone may still admit a race. Establish actual isolation, conflict handling and the scope of the lock. Race two writers using the real store.

If payment follows, the local commit creates a **hold**, not a paid booking. Record the intended action durably with that hold when a crash must be recoverable. Call the provider outside the lock. Confirm on a known success. Release on a definitive refusal. On timeout keep the hold unresolved, reconcile by stable identity, and resolve the race between expiry and a late success. If expiry can win, define who refunds or flags a charge. Never promise a rollback of an external effect.

When a later step needs a result, show how it gets back to the workflow. For example, the receiver can commit a reply with its effect and relay that reply until accepted. Alternatively, expose a status lookup by operation identity and let the workflow resume by polling.

For a distributed workflow, bound retries per step. Once exhausted, persist the unresolved state and let the responsible owner reconcile the outcome before any retry or compensation. A compensating action has its own identity, can itself fail and needs a recovery path. Progress through steps does not establish a shared atomic commit.

Test success, forbidden transition, conflicting edits, local failure before commit, interrupted handoff and replay. Check both externally visible result and durable state. [Service internals](service.md) covers duplicate handling and [module workflows](modules.md) covers deciding between direct and deferred collaboration.
