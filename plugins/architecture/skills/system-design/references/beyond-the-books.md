# What the sources do and do not establish

The [source map](source-map.md) lists direct support. An ID identifies the nearby concept only. The following distinctions govern this entire skill.

## Cross-source interpretation

| Tension | Resolution used here |
|---|---|
| FA13 permits shared storage. FA17 and BM4 stress isolation. | Separate the authority for a transition from the physical store. Restrict writes now, separate storage when isolation, availability or release needs justify losing local joins. |
| FA18 favors simple synchronous calls where practical. BM9 and SI4 expose temporal coupling and buffering. | Base the choice on the caller's completion promise, burst shape and ability to operate the backlog. |
| SI11 discusses quorum overlap. BM26 considers partitions. | Specify operation semantics, authority, conflict policy and failure scope. Require evidence for the configured protocol before promising freshness. |
| SI19 and SI22 illustrate precomputation. BM27 and FA4 emphasize costs and alternatives. | Price amplified writes, staleness, cold recovery and ownership before optimizing a hot path. |
| FA20 prioritizes risk. BM19 and BM21 stage and test releases. | Use a measurable gate and named recovery owner proportional to harm. |

## Additional engineering

- [Data](data.md) adds race tests, serializable conflict handling, atomic outbox and consumer records, source identity and reuse, scope and expiry of retry identity, sequence gaps, guarded transitions, external reconciliation, writer fencing and cache-fill races. The books' discussion of sagas, acknowledgments and replica overlap does not prove these guarantees for an unspecified product.
- [Capacity](capacity.md) adds steady-flow concurrency, live drain, resource and shard bounds, percentile cautions and cost equations. [Scaling](scaling.md) adds diagnostics, benchmark design and move checks. Recompute examples. In [SI15], ch8, PDF 120, the 365 billion records already include ten years. At 100 B each that is 36.5 decimal TB before overhead. The source calculation multiplies by ten again.
- [Resilience](resilience.md), [operations](operations.md) and [migration](migration.md) add replay controls, disaster drills, safe authority transfer, decision history and late corrections, tenant lifecycle, alert policies and rollback gates. OWASP and Google SRE links there are additional sources. Verify organizational and jurisdiction-specific obligations separately.

## Technology and procedure

[.NET notes](stacks/dotnet.md) are stack-specific applications backed by the linked documentation. The three books do not establish behavior of the target packages. Check the installed version.

Mode selection, routing, discovery prompts, scoring, review priorities, suggested acceptance checks, diagrams, examples, numerical scenarios and output templates are original procedures. Treat their inputs as illustrative. None is an author-prescribed threshold, product limit or claim about the user's system.
