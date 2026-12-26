# Which constraint changes the design?

Derive structural requirements from business concerns, including implicit ones [FA5]. A wish list of every desirable quality hides conflicts [FA4]. Use the scope and estimation steps from Xu [SI7] to decide where to investigate. The following interview is a synthesis. Skip questions resolved by evidence.

## Establish the decision

Read the smallest useful slice of documentation, recent incidents, traces, cost reports, tests and deployment manifests. Check the deployed version and observation window. A target in a proposal is a requirement. A chart from an idle staging cluster says little about launch capacity.

| Ambiguity | Ask or infer | Decision it changes |
|---|---|---|
| Scope | Who initiates the journey, who consumes its result, what counts as done, what is excluded? | Path, actor permissions, authoritative mutation |
| Shape | Active users by region, writes per actor, payload distribution, peak window, fan-out, growth horizon, busiest tenant? | [Sizing](capacity.md), locality, admission |
| Correctness | What harm would a duplicate, omission, stale result or conflicting edit cause? What loss or delay is tolerable? | Transaction, [read guarantees](data.md), reconciliation |
| Reliability | Which users, operation, percentile, measurement boundary and window? What can degrade? Recovery deadline and acceptable loss after which disaster? | Latency budget, redundancy, [restore plan](resilience.md) |
| Constraints | What may cross trust, tenant or geographic boundaries? Required retention, erasure, audit, existing contracts and supported clients? | Data placement, access, [rollout](migration.md) |
| Feasibility | Who builds and pages, with which skills and managed services? Deadline, ongoing spend ceiling, migration window and temporary duplicate cost? | [Structure](styles.md), delivery sequence or reduced scope |

Rank the few drivers that affect structure. Distinguish hard obligations, negotiable targets and speculation. Translate each deciding quality into **stimulus → environment → observable result → threshold → owner**. This adapts measurement and fitness functions [FA6]. Example target, subject to confirmation, “During a reconnect burst at closing time, 99% of authorized clerks can retrieve the last accepted receipt in 2 s, measured at the counter over the busiest hour.” Check rejects and timeouts too.

When two goals collide, show one counterexample. Two disconnected sites selling the same last seat cannot both guarantee immediate success and unique allocation. Options include waiting for the authority, allocating non-overlapping rights ahead of time at the cost of stranded stock, or promising a pending request. Ask which loss the business can bear. If no answer is available, preserve the hard invariant and mark the availability concession.
