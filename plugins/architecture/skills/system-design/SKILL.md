---
name: system-design
description: Design, review or evolve software systems across stacks. Use when deciding what to build or split, where state should live, how much traffic fits, what happens on a retry or outage, or how to migrate safely. Use for incident and configuration reviews involving dependency timeouts, exhausted pools or slow critical paths, growing queues, stale caches, duplicate effects, shared databases, service boundaries, capacity or cloud cost, disaster recovery, production readiness, and reviews of diagrams, repos or rollout plans. Skip isolated class refactors, endpoint shapes and test writing.
---

# System design

Read the project instructions and evidence first. Lead with the decision the user needs.

- **Design** the simplest system the team can operate. Show the critical path and first limit.
- **Review** the highest-impact risk first. Locate it, explain the consequence and give the smallest fix. Leave files unchanged unless asked.
- **Evolve** in stages. Show what stays compatible, when to stop and how to recover after irreversible effects.

For a narrow question, give the deciding fact, consequence and check. For a larger decision, answer three questions.

1. **What must hold?** Separate constraints and measurements from assumptions. Ask only what changes the choice. Offer a safe provisional rule for approval or say what must wait.
2. **What does the choice cost?** Compare viable options under the same workload, guarantees, staffing and budget. Explain what the recommended safeguard makes slower, costlier or unavailable. Check the arithmetic and show the values and units that decide it.
3. **Where could it break?** Trace one operation and a credible exception from the evidence. Who can act, where does the decision commit, and what does the user see? Distinguish failure from uncertainty. Show how to recover. Give a test with an observable result that would change the recommendation.

## Look up only what you need

Skip guides when the evidence suffices. Otherwise open the most relevant one first.

| Decision | Guide |
|---|---|
| Scope or structure | [Requirements](references/requirements.md) · [Styles](references/styles.md) · [Boundaries](references/boundaries.md) |
| Load, cost or contention | [Capacity](references/capacity.md) · [Scaling](references/scaling.md) |
| State, retries or outages | [Consistency](references/data.md) · [Resilience](references/resilience.md) |
| Review, operations or change | [Review](references/review.md) · [Operations](references/operations.md) · [Migration](references/migration.md) |
| Implementation or artifact | [.NET](references/stacks/dotnet.md) · [Formats](references/outputs.md) · [Example](references/examples/dispatch.md) |

Leave class patterns, API contracts and test design to their respective skills when useful. No dependency is required.

For book questions use the [source map](references/source-map.md). Give chapter, section and PDF page. Distinguish the author's claim from [additional guidance](references/beyond-the-books.md) and flag gaps.
