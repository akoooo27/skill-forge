# Which changes will reach the database?

## Inspect the unit of work [A04, A16, B04, B05, B06, B24, B25]

Follow construction through disposal. A request-scoped context can fit one short operation. For long-lived components or independent parallel tasks consider a factory and a context per unit. Await each operation before reusing the instance. Async can free a waiting thread without shortening the database command. Check both sync and async save paths when auditing or intercepting.

List each entry by key, state, original/current values, modified properties and relationship. Compare with executed INSERT, UPDATE and DELETE and a new-context read. Tracked edits are detected against snapshots. SaveChanges considers pending changes across the context. A detached or no-tracking result alone has no such pending change. Find can reuse an already tracked key. Check whether another command actually ran before treating a repeat lookup as a refresh.

| Intent | Narrow change | Common false success |
|---|---|---|
| Insert | Add the graph with existing principals tracked or referenced by FK to avoid reinserting them. Inspect generated keys and dependent FKs after saving. | A default generated key in a detached graph may cause an insert when an edit was intended. Update is no existence check. |
| Patch | Requery the scoped tracked row, handle absence, assign allowed fields, carry the original conflict value if required. | Calling Update on a sparse object can write defaults into unrelated fields or FKs. A fresh reload alone loses evidence of an earlier edit. |
| Avoid a read | For trusted known identity and original state, compare attaching then changing only the intended property. Verify modified flags, token and rows affected. Test same-value input after divergence. A tracked property left unchanged may be omitted from SQL. | Attach assumes the supplied state matches the store. Values set only before attach may appear unchanged. Check shadow FKs and missing rows. |
| Replace or reconcile children | Compare submitted and existing identities. Distinguish add, change, unlink and explicit deletion. Inspect states before save. For mixed graphs consider explicit state decisions or TrackGraph. | An omitted child on a partial screen is ambiguous. Test unchanged siblings and rejected foreign keys. |
| Delete | Decide hard delete versus a state change. Inspect dependent behavior with and without loaded navigations. | A filter can hide a row still present in storage. Verify physical and normal query results separately. |

For the graph and delete decisions see [mapping](modeling.md). For stale input see [conflicts](conflicts.md). [B13, B15, B22, B26]

## Which layer enforces the invariant? [A05, B12, B23]

Validate the business rule before committing for useful feedback. Also test the actual constraint with a second writer. For a unique operation reference, let two callers observe absence before both attempt insertion. Verify the winner, specific failure and stored count. Inspect the failed command and provider evidence before interpreting a save exception as a duplicate. A failed insert is different from a protected update matching zero rows.

## Is a set operation justified? [A10, A16, B25, B27, B33, C14]

For one uniform change over many qualifying rows compare an EF7+ ExecuteUpdate or ExecuteDelete with loading, editing and saving tracked entities. UpdateRange still works through tracked state. The set command runs directly without waiting for SaveChanges. Inspect its predicate, number of affected rows, required dependent changes and any save-based audit or soft-delete behavior it skips. Verify stored results independently. A separate read does not update the original tracked instance. Before later saves reload the affected entry when local edits can safely be replaced, or finish the unit of work and use a new context. Preserve unrelated pending edits. [B27, B38] If the decision relies on a previous read and uses a token, locate the original-value comparison and token change in SQL. For an operation using only current database values, test whether the single command’s predicate and update already enforce the rule under competition. When exactly one row must change, check the returned count in code before dependent work. Verify that a zero count stops this attempt’s dependent writes. In the [stocktake experiment](../examples/Writes.cs) the tested ExecuteUpdate over ID alone left the application revision untouched, allowing a stale tracked save. Compare the explicit revision predicate and advancement there with [tracked conflict handling](conflicts.md). [B21]

**What should the caller see after zero rows?** For a replayable operation, stopping this attempt does not tell you whether another attempt already completed the same request. In the [original replay exercise](conflicts.md), end the transaction, check durable identity independently and return a matching saved result even on this early exit. Reject a key reused with different intent. Test this against a distinct competing request.

Prove any shared transaction with subsequent work using a forced failure. Keep tracked domain edits when they carry required per-row logic.

Profile detection work before changing tracker settings. Compare number of tracked entities and saves against time in the database. Clearing tracking discards pending work. Measure any reduction in command count alongside affected state and write cost.
