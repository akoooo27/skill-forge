# From a slow request to a defensible change

## Locate the cost [B32, B33, B34, C07]

1. Define the operation and target. Separate request elapsed time, database commands, materialization and work after enumeration. For a throughput issue record load as well as latency. A fast query on a small development database is weak evidence about growth.
2. Capture all executed statements, parameter types, representative common and rare values, row counts, projection width, order and frequency. Preserve the data distribution, engine settings, indexes and warm-up conditions. If only LINQ is available, name suspected work and request the discriminating SQL or plan. Do not invent a measurement.
3. Repeated child commands or huge joined results lead to [query shape](queries.md). For a single expensive command, match its plan to the **same** SQL and values. Compare estimated and observed rows where available. Account for sort, join, lookup and repeated operation costs. Estimates alone cannot establish elapsed time.
4. Compare one change at a time. Check same scoped ordered result, including empty results, exact boundaries, ties and nulls. Repeat on representative data and under relevant load. Report command counts and elapsed samples separately. Retain the original if differences are immaterial or displaced costs dominate.

## What work does the index actually avoid? [C01, C02, C04, C09]

Trace a B-tree lookup as descent, leaf range walked, then table fetches. Distinguish the predicates defining start/stop, predicates tested while scanning index entries, and checks after fetching rows. An index condition may save table lookups while doing little to bound the walk. Few rows returned can conceal a huge range. If a broad scan is appropriate, a seek label is no goal in itself.

**Example.** For `Tenant = @t AND State = @s AND WhenUtc >= @lo AND WhenUtc < @hi ORDER BY WhenUtc, Id`, compare existing keys with `(Tenant, State, WhenUtc, Id)`. Two equalities can fix a prefix, then time bounds the walk, then Id breaks ties. With `(Tenant, WhenUtc, State)`, state may filter inside a wide time range. If State is optional, putting it second can disrupt time order across states. Test both requests, skew, directions, cursor depth and write mix before selecting a key. Column selectivity alone does not decide order.

| SQL symptom | Candidate and limiting case |
|---|---|
| Function on a date or implicit conversion | Check parameter and column types. Compare a bare column against typed, half-open day bounds computed for the required calendar. Write both original and intended intervals in the stored representation. Mark inclusion under each predicate for every boundary row, including next midnight. Sum each set independently. Match an expression index only where supported and semantically equivalent. [C05, C06] |
| Case folding, leading wildcard, optional OR | A transformed expression may need a matching index. Only a usable literal prefix before the first wildcard can narrow ordinary LIKE access in Winand's examples. Preserve case and search semantics. Compare parameterized predicates composed only for active options with one all-purpose expression. [C03, C05] |
| Small active subset | Consider a filtered/partial index if supported and the actual predicate qualifies. Check parameterized plans and other states. A permanent status value in the filter may be redundant in the key. [C06] |
| Many lookups | First narrow projection. A covering index may remove table fetches but widens the index. Verify the actual access and maintenance cost. [C09, C14] |
| Large join | For nested loops inspect outer rows times inner work, particularly missing inner access. A hash join may suit larger equality inputs. Check build size, extra sorting or spill evidence before changing the query. [C08] |
| Sort or grouping dominates | Ask whether the same access path produces the requested order. Full reversal differs from mixed directions. Check null placement. Ordered input can support streaming groups. Compare with hash or sort plans. A limit may still follow a large sort. [C11, C12] |

For each predicate name the observed bound, residual or unknown. Price storage, insert, delete and changes to indexed values. Check overlap with existing keys and uniqueness responsibilities before consolidating. Compare read gains with write measurements. For deep navigation compare [seek and offset](queries.md) before adding a covering index. [C14]

## Read the right plan

These are historical examples from Winand's Appendix A. Verify current engine behavior. Use nonexecuting plans when execution is unsafe. Never run a mutating statement for a diagnostic experiment on real data.

| Product | Inspect |
|---|---|
| Oracle [C15] | Match operation IDs to access and filter details. Check whether a filter acts on the index or on table rows. |
| PostgreSQL [C16] | EXPLAIN the appropriate prepared execution for bound inputs. ANALYZE actually runs the statement. In the book both bounding and index-filter tests can appear under Index Cond. Compare key order and missing leading columns. Inspect Filter separately. |
| SQL Server [C17] | Obtain operator details, including Seek Predicates versus Predicate, lookup, sort and rows. A cropped graphical plan may omit the deciding information. |
| MySQL [C18] | Check type, key and Extra. In the book an index scan can traverse the full index. Covering access and narrowing a range are separate questions. |
| SQLite | The appendix provides no SQLite operator guide. See the [lab observations](../examples/providers.md) only for the tested plan and version. |

## Check a range before claiming a total

Use a local calculation on synthetic or redacted input. This [optional checker](check_ranges.py) compares two explicit half-open intervals. It does not infer a time zone, convert application calendars or run SQL. Establish both start/end pairs from the project first. Use offset timestamps to microsecond precision and integer units. Rows are numbered in input order, starting at 1.

From this guide's directory with Python 3.9+ run

```sh
python3 -B check_ranges.py --self-test
python3 -B check_ranges.py --old 2031-08-01T00:00Z 2031-08-02T00:00Z \
  --new 2031-08-01T00:00+02:00 2031-08-02T00:00+02:00 \
  --row 2031-07-31T23:00Z 7 --row 2031-08-01T22:00Z 11
```

The old interval contains row 2 only (11). The new one contains row 1 only (7). Equal counts can hide different records. Compare with provider results separately.
