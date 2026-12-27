# What would disprove the change?

Use project tests first. These are original test designs based on [A20, B36, B37, B38]. First inventory supplied evidence without file-type filters. Preserve the given transaction boundaries, operation order and inputs. Show how the failing variant would fail this exact test. Select the row matching the claim.

| Claim | Minimum useful challenge |
|---|---|
| It compiles and translates | Build the actual target. Execute the composed expression on the intended provider, including terminal operator. Capture commands and inspect cardinality and values. |
| The model enforces the rule | Apply the expected schema to an isolated database. Attempt valid and invalid writes including one outside the application path. Identify the specific constraint or failed predicate. Verify durable rows from another context. |
| The query is equivalent | Compare ordered IDs, duplicates, projected values, totals, missing relations, tenant boundaries and page ties. For exact totals test zero rows, both signs, ties, near ties, high valid magnitudes and overflow. Check intermediate and final conversions. Count commands through the consumer. For a performance claim follow [measurement](performance.md). |
| The update is narrow | Seed non-default values in fields omitted by the edit. Inspect modified state and SQL. Read again independently, including related rows. |
| Concurrency is resolved | Use two contexts that read before either saves. Commit one, then attempt the other and verify both caller outcomes and the stored invariant. Repeat with reversed order, deletion, duplicate request and stale form where applicable. If the fix blocks the second operation earlier, pause the winner, start the waiter, release the winner and verify what the waiter then sees. A barrier after a blocking step may never open. Controlled interleavings do not measure contention. |
| Several changes are atomic | Force failure after the first successful save and before final commit, plus a business rejection. Verify all affected tables and external effects separately. Include success and replay paths. |
| Upgrade preserves data | Recreate the preceding schema, populate realistic old records, run reviewed steps, check key-to-value correspondence, old and new clients, interruption and recovery. A clean create alone misses the hazard. |

Mocking can isolate an application decision. It cannot establish generated SQL, transactions or enforcement. Smith describes SQLite in memory with a kept-open connection for isolated relational tests. His type and schema examples illustrate why a passing substitute run cannot settle another engine's behavior. Use a production-type disposable database for those claims. Keep test setup separate from execution to expose tracking artifacts. Isolate shared fixtures and verify cleanup before repeating.

For performance evidence record versions, distribution, warm-up, sample count, load, commands, plans and result checks. State what remains untested. If execution is unavailable give the concrete test and expected observation without claiming success.
