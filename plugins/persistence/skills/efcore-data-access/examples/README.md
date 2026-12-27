# Reproduce the failures and repairs

From the repository root with the .NET 11 SDK, NuGet access or cached packages, Bash and (for PostgreSQL) OpenSSL and a working Docker daemon, run

```bash
X=plugins/persistence/skills/efcore-data-access/examples
bash "$X/run.sh" both
bash "$X/versions/run.sh"
```

Use `sqlite` or `postgres` instead of `both` to isolate a failure. The runner builds a temporary copy of [Lab.csproj](Lab.csproj), creates unique SQLite files and starts its own loopback-only PostgreSQL 18.6 container. [Program.cs](Program.cs) captures executed commands. Exit cleanup removes the temporary directory and any container started by the script. No application connection string is accepted. The version experiment uses a separate open SQLite memory database per build.

The [recorded runs](providers.md) give exact versions, SQL excerpts, results and limitations. Each test runs a defective operation deliberately and verifies the corrected outcome. A failed assertion exits nonzero. The code, fixtures and provider details are experiments. Bracketed IDs trace the principles to the [source map](../references/source-map.md).

### Reservations · [Writes.cs](Writes.cs) [A05, A10, B12, B21, B22]

Never sell the last unit twice or consume stock on a repeated request. Two contexts stage against the same stock. A configured but unchanged revision permits two claims. Advance it with each accepted write and persist the claim in the same save. Observe the revision predicate, losing writer, unique request replay and final state. Repeat after the last unit sells. A different buyer must be rejected while the winner can recover its result. A separate stocktake uses direct updates with and without a revision guard against a pending tracked reservation. The key denotes one fixed stock request in this lab. It does not define how conflicting payloads should be reconciled.

### Orders · [Queries.cs](Queries.cs) [A07, B08, B14, C12]

The dashboard must preserve tenant-local identity, exact totals, latest shipment and every tied order. Composite keys connect customers, orders, lines, payments and shipments. Contrast unfiltered scope and six per-order total queries with a filtered summary projection. Compare date-only and compound continuation. A tracked graph could suit editing but loads more than a summary needs. The experiment protects the order query. It does not implement authorization for arbitrary child-set access.

### Settlement · [Writes.cs](Writes.cs) [B21, B23, B28]

A 300-cent debit and credit plus a posted receipt must commit together. Fail after the first save and inspect the independently visible partial debit. Enclose both saves in a transaction. Check rollback, an intervening deposit and a successful posting. A single save is an alternative when the intermediate stage need not be persisted. There is no external payment gateway or transient retry here.

### Reporting · [Queries.cs](Queries.cs) [B32, C04, C07, C11, C14]

An ordered report filters a 24,000-row skewed data set to 120 records. Compare logged SQL, plans and five warm samples per variant with and without a composite index. Every ordered result must match. An index for this narrow slice adds write work and may not suit broad reports. The experiment does not measure that trade-off or concurrent load.

### Customer migration · [Evolution.cs](Evolution.cs) [A18, B17, B18, B19]

A rename must preserve existing names during a client transition. Disposable drop/add demonstrates why counts alone fail. Exercise an insert omitting a required legacy value. A late old edit then leaves a populated replacement stale. Read the old authority until legacy work drains. With edits paused, reconcile differences before switching to new-first reads with fallback for gaps. Separate migrations expand, then fill remaining gaps after retiring old writers. Simulate an interrupted copy, preserve a new edit and inspect history on replay. A coordinated rename is simpler when no old readers remain. This is a hand-authored execution exercise without a scaffolded snapshot or final drop. Down refuses a potentially lossy reversal.

### Legacy contacts · [Writes.cs](Writes.cs) [A16, A17, B24, B25]

The active directory's public fields and code order must survive a display-name patch. Compare materialize-then-filter with a server projection. Observe a detached full update clearing unsubmitted fields, then load a scoped row and change the name alone. An attached partial edit can save a read if the original state is known. Keep the database naming convention. This fixture tests a narrow code alphabet and no concurrent contact edits.

### Archive compatibility · [versions/Program.cs](versions/Program.cs) [B08, A09]

The archive may include closed tickets but never another team's or restricted tickets within the team. [Build](versions/Filter.csproj) the same scenario on EF9 and EF10. Both reproduce blanket bypass. Compare restoring both the team and restriction predicates explicitly with disabling only the named closed filter. Inspect both final SELECTs and the three asserted ID sets. Only the SQLite provider is compared across versions.
