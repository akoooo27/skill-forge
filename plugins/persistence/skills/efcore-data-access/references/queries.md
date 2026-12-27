# Why did this read return the wrong rows or do too much work?

## Check an unfamiliar operation before relying on it

1. **Does the exact database function exist?** Verify the signature on the target schema or demonstrate a successful call there. Mapping and database object creation are separate [A06]. Project DDL alone describes intent. A substitute engine cannot prove availability [B36].
2. **Does EF issue that operation?** Execute the composed query with the resolved provider. Compare SQL, parameter types and values with the business rule.
3. **Does the result agree?** As an original test for exact arithmetic, trace one positive and one negative boundary, intermediate scale and a large total through the final conversion. Test the order of conversion and aggregation.

Without evidence, present the calculation as logic to implement and test. If it needs a new database routine, supply its logic, identify it as a new dependency and include deployment and verification. Never promise a built-in function from memory.

## Trace the boundary [B02, B03, B09, B39]

Find the first enumeration or terminal operator. Walk every subsequent filter, ordering, aggregate and navigation access. Compose reusable predicates and projections over IQueryable while the provider can translate them. Materializing the whole set before filtering moves work and may change the result when a limit comes first. Compare the final commands, parameter types, rows read and returned values.

Smith describes pre-3 implicit client work and the later restriction to final projection. If a helper in a predicate fails translation, isolate the smallest failing expression on the target provider. Move a calculation on inputs outside the query or express it with translatable operations. Keep presentation-only formatting in the final projection. If software evaluation is necessary, establish that the prefiltered set is small and complete for the required result. Taking 20 rows before testing eligibility does not produce the first 20 eligible rows.

When counts disagree, first identify what one row means at each stage, for example a link, an entity or a group. Reconcile each count on the same snapshot and scope, including excluded and repeated keys. For counts or totals, try a scalar GroupBy key followed by Select of keys and aggregates. Inspect grouping and aggregate SQL. Compare empty groups, nulls and multiple children against hand-computed totals. Do not infer that arbitrary grouping objects translate, or that a limitation in EF5 persists. For a left join preserve parents with no match. Gorman's EF10 LeftJoin example has the same SQL as the earlier pattern. A syntax change alone establishes no speed gain. [A13]

## Choose the shape, then the tracking [A07, B02, B07, B08, B33]

| Need | Try | What to verify |
|---|---|---|
| List, summary, report | Project only required scalars, including navigation values and aggregates. | Check SELECT columns, joins, total rows and command count through serialization. Do not load graphs merely to count children. |
| Modify a known graph | Track it and eagerly load the required paths with Include / ThenInclude. | Match entity identity and missing relationships. A stored FK alone does not mean the navigation was loaded. |
| Occasional extra branch | Explicitly load it on demand. | Count recurring child commands as parent count grows. Lazy access in a loop can hide the same N+1 cost. |
| Several large sibling collections | Compare a joined graph with split loading where available, or project the smaller result actually needed. | Two nonempty siblings of sizes 8 and 12 can yield 96 joined pairs per parent. Count duplicated parent bytes against extra commands. For a consistent view, trace intervening writes as below. |
| Read-only entities | Compare AsNoTracking with tracking. If shared object identity matters, test AsNoTrackingWithIdentityResolution on supported versions. | In Smith's example plain no-tracking materializes duplicate instances for one related key. Test reference identity as well as values. A scalar-only projection gives no basis to claim a tracking speedup. |

### Several commands, one view? (Project evidence only)

Never cite a loading reference for isolation. For a project requiring consistency, use its actual isolation settings and observations. Walk the supplied interleaving command by command. Compare the returned tuple with each possible committed tuple. For a controlled interleaving predict one exact result per attempt. Test replay separately, tracking what state or effects carry over.

### Can I trust this navigation?

A context can connect separately loaded entities by FK. Seed in one context, read in a clean one, then repeat after loading a related set. Differences can explain why a navigation appeared populated in a test. Never infer completeness from a nonempty collection. Test a previously loaded but now excluded child. Removing eager loading and reading a navigation after materialization may expose an object already connected by fixup. Inspect the SQL join separately. If the parent must survive a missing or filtered match, test a projected outer join over the scoped related source and account for its null result. [A13, B07, B08, B38]

## Scope before exceptions [B08, A09]

Trace how the current tenant reaches the context, which entities have filters and which calls disable them. An archive view that bypasses **all** filters can also expose another tenant. On EF10, name independent predicates and disable only the archive predicate, e.g. `IgnoreQueryFilters(["Archived"])` when that exact filter is configured. On older targets inventory **all** disabled predicates. Preserve every nonexempt restriction on each affected source, including related data. Restoring tenant alone can still expose a restricted record within that tenant. Verify the normal view, exception view and projected children with two tenants, overlapping local identifiers and every relevant status. A read filter is no evidence of write authorization. Inspect the update path separately.

## Ordering and continuation [B03, C11, C12]

Use a total order before limiting. Offset supports arbitrary jumps at the cost of discarding earlier rows and possible page drift. For forward continuation compare a seek on the **entire** last tuple in the requested direction. For two descending, non-null keys and a unique Id within the filtered scope, an original example is

```csharp
var page = await scoped.Where(x => x.Day < day || (x.Day == day && x.Id < id))
    .OrderByDescending(x => x.Day).ThenByDescending(x => x.Id)
    .Take(size).Select(x => new { x.Day, x.Id }).ToListAsync();
```

Omit the boundary on page one. For mixed directions reverse only the appropriate comparison. If nulls are possible establish their placement first. Test ties across pages, deep positions, inserts and changes to sort values. This predicate alone promises neither a snapshot nor a particular access path. Winand shows this OR form becoming a residual filter. On the same descending keys compare the equivalent `x.Day <= day && (x.Day < day || x.Id < id)`. The leading bound may expose a usable range. Check actual rows examined and [index order](performance.md) on the target. [C12]

## When LINQ is insufficient [A06, A12, B27, B34, C03]

Capture the expensive or untranslatable fragment. Compare a mapped view or function, parameterized SQL, and the simplest equivalent LINQ under the same workload. For a reusable keyless result check its mapping. For an unmapped DTO, Gorman's EF8+ Database.SqlQuery<T> example requires matching returned columns. Distinguish a parameter in application code from how the provider actually renders values in SQL. Inspect both empty and representative inputs before assuming command shape or plan reuse. [A13, C03] Bind input values through parameters or a parameterizing interpolated API. Avoid assembling user values into raw SQL. Verify scope predicates in the actual statement, result shape, nulls and composition support. For direct commands check affected rows and refresh stale tracked values.
