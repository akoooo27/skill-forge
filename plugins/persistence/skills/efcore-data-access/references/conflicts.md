# Who wins, and what commits?

Draw two ordered histories. Mark what each caller read, the original value it still knows, the change it requests, each save and the commit. Decide which outcome the business accepts **before** choosing a mechanism.

## A stale decision [B21, B22, B23]

1. If overwriting is acceptable for this field, explain why. Otherwise identify exactly which competing changes invalidate the decision. A property configured with IsConcurrencyToken compares its **original** value in the write predicate. A token that stays unchanged through a competing update cannot signal that update. Check all relevant writers. For direct SQL inspect affected rows. [B27]
2. For whole-row changes Smith demonstrates SQL Server rowversion and discusses PostgreSQL xmin. Verify generation and mapping on the actual provider. Do not transplant a byte-array declaration or assume a timestamp means wall time. For an application-managed version, inspect the new value on every protected write.
3. For a disconnected form, keep the version the user saw. At save compare against that version, e.g. set the tracked property's OriginalValue to the submitted original. Loading the latest row and using only its fresh token protects a shorter interval. Inspect SQL for key and original token and verify a stale edit does not overwrite the winner.
4. On DbUpdateConcurrencyException compare original, proposed and current database values. A missing row needs a deletion outcome. For conflicting intent return a conflict or ask the user to resolve it. Merge only under an explicit rule. If recomputing, revalidate on current data, update the original comparison values and save again only after resolution. Test a second conflict. Reissuing the stale command unchanged is no policy.

**Counterexample.** Two readers each see one item. Each inserts a different reservation. Identify the common protected write before claiming a token prevents overbooking. If neither modifies the checked row, show where a conflict could be detected. Test both accepted count and stock, including a repeated request. In a duplicate race, let both callers miss the initial lookup. After the losing save fails and its transaction ends, verify which request and result actually committed before classifying the outcome. See [Reservations](../examples/Writes.cs). This is a synthetic invariant test. [B21, B12]

## Partial completion

- For changes that fit one relational SaveChanges, test failure within that save. If several saves must succeed together, place them in the same explicit transaction and commit only after all stages succeed. On exception **or returned business error** roll back or dispose without commit. Verify through another context after disposal. [B23, A17] Trace a late constraint violation through rollback before claiming two effects persisted. Distinguish repeated attempts from repeated commits. A unique insert can abort a losing transaction without preventing an unrelated stale decision. [B12]
- Inventory direct commands, procedures, other contexts and external effects separately. Establish participation. A database rollback alone proves nothing about an already sent notification. For event-driven work test both a handler failure and a failure after saving. State which effects can occur twice. [B29]
- Separate transient execution failures from stale decisions. Smith's SQL Server execution strategy controls the entire explicit transaction including its creation, reads, saves and commit. Smith's simple inserts reuse the context. His warning concerns repeated changes to captured state. [B28] A factory can create another context. [B05] In the [settlement experiment](../examples/Writes.cs) the original tracker still showed a debit after rollback.
- Atomicity does not establish which competing read is visible. Inspect the configured isolation, engine, lock duration and competing access. Reproduce the required interleaving in separate contexts, record blocking, errors and final rows. Smith's cache example identifies a locking cost. The books give no portable isolation-level selection table or general resolution protocol for uncertain commits. [B34]

For a transfer, fail after the debit, before commit and during a stale credit. Assert both balances, their sum, ledger rows and caller result independently. Include the successful path so an implementation that always rejects cannot pass.

## Can the actual code run twice? (Original design exercise)

**Attribution boundary.** The books describe transaction scope, replay, unique keys and context creation. They do not prescribe durable receipts, uncertain-commit recovery or external delivery. Present the following as a proposed application of those mechanisms to a project invariant. Do not cite it as a book protocol.

Trace the **snippet alone**, including failures during result retrieval. A safety condition mentioned only in prose is absent from the implementation. Before choosing a design, answer three independent questions.

- **Identity.** Which fields bind a key to an intent, in what scope, and from what point? Can a losing key later name another target?
- **Outcome.** Which results are final? May a previously rejected request try again with the same intent?
- **Effect.** What may be published after each outcome? A winner-only event cannot by itself establish the identity of unsuccessful requests.

**If every accepted command ID must remain bound**, verify an existing authoritative binding or design a separate durable one. For example, persist the unique key and intent even on a business loss that reserves the identity. Commit only permitted state on that path, with no winner effect. On collision, discard the losing attempt before comparing stored intent. A match still needs the outcome rule. A mismatch must not operate on the new target. Test a losing ID against a second eligible target and race identical IDs with different intents. Treat the design as unverified until those tests pass.

**Success-only variant.** Use this narrower sketch only when the project allows *unbound* failed requests. It assumes atomic writes, a durable result and a unique request key.

```text
outcome = provider strategy invokes an attempt:
    using fresh work context and transaction created inside this attempt:
        read durable result by request key
        if found: return saved success on matching intent, otherwise reject
        re-read inputs and rebuild changes
        if business rule fails or protected update affects zero: abort with reason
        save required changes and unique receipt with intent and result
        if any required step failed: abort with reason
        capture saved result, commit, return confirmed success
    dispose transaction and context on every exit (roll back if still uncommitted)
    on rejection, stale save, ANY unique collision or uncertain commit:
        look up request in a fresh context after disposal
        if completed for same intent: return saved success
        if found with other intent: return rejection
        otherwise preserve rejection, failure or uncertainty
        propagate retryable failures to strategy for whole-attempt replay
outside strategy:
    if outcome is not confirmed success: return it without dispatch
    return confirmed result and handle any required effect under its own delivery policy
```

**Resolve the winner before returning to the caller.** For this design each of these exits requires a fresh durable lookup after disposal.

| Exit | What the failed attempt tells you |
|---|---|
| Zero affected rows, stale version or lost eligibility | This attempt cannot proceed. The winner could be the same logical request. |
| Duplicate insert | Which key failed? A request collision, a child key owned elsewhere and invalid duplicate input can require different outcomes. Verify the stored owner before classifying. |
| Lost commit acknowledgement | The outcome may be unknown even after a timeout. |

For **every row**, a completed match means return the saved result. Different intent under that identity means reject key reuse. Otherwise preserve the actual rejection, failure or uncertainty. Absence alone cannot settle an uncertain commit. A confirmed permanent conflict needs the project’s rejection path. Replaying unchanged input cannot remove that conflict.

**Which guard fires first?** Two attempts can miss the lookup. The losing writer may hit an exhausted balance, stale token or zero affected rows before it even tries to insert a duplicate. That alone cannot identify the winner. Test the same request twice, key reuse with changed intent and different requests competing for the same target. Force a failure between saves and loss of the commit response. See the [last-unit replay](../examples/Writes.cs) for the early rejection case. If more reads are needed after commit, test their failure without replaying unguarded writes.

**Can an effect be missed?** End the process after commit but before the call, then trace what happens if the caller never retries. An idempotency key addresses repeats of a request that reaches the service. It cannot initiate the first attempt. Without a demonstrated recovery path, report that delivery is unproven. Test loss of the external response separately.
