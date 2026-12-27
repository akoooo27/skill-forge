# Design a modular monolith

**Direct support** [F3] [F6] [B1] [B2] [B3] describe domain partitions, change coupling and owned state. [G1]–[G6] are choices and observed exceptions in a particular implementation. See the [pinned registration trace](source-map.md#registration-trace) before claiming how it works.

## Derived application

Start from a capability someone is responsible for. For each business verb, list who may approve it, facts needed, tables written, words with local meanings, team changing the rule and consumers of the result. Group operations that protect one promise. Test the grouping against the last two difficult changes, a correction by an operator and one report. Separate vocabularies and change cadences favor a boundary. Repeated coordinated edits, a cycle of synchronous lookups or a mandatory joint commit argue for reconsidering it. One module per table usually scatters the decision.

For example, purchasing authorizes spend. Receiving records physical arrival. Accounting may post later. If authorization and spend reservation cannot disagree even momentarily, keep them under one atomic decision. Define whether an unposted receipt is visible. If it cannot exist, asynchronous posting alone cannot meet the requirement.

Before recommending project splits, compare the existing and proposed build and test paths against the team's CI budget. Measure a representative single-module edit and a contract change that affects consumers. If the build exceeds the limit, address the measured slow step or consolidate projects while retaining required checks. A single deployable still needs an integrated build.

### Implement a boundary

- Expose the smallest operation and result with business meaning, such as `RecordReceipt(orderId, receiptId, units)`. Publish the conflict, retry and freshness semantics. Keep command handlers, persistence entities, change tracking, repository implementation and internal events private. One assembly per module earns its cost when `internal` needs to block callers. A separate contracts assembly is useful when consumers must not reference the implementation. A single project with tested namespace rules costs less for a small team.
- Let the host reference module registration points and compose concrete adapters. Supply shared configuration or a connection factory where appropriate. An individual container per module costs more to initialize, scope and debug [G1]. A normal host registration method per module often suffices.
- Assign writes and schema migrations to the owner. Separate tables or schemas in one database can suffice. Consider permissions when there is evidence of unauthorized direct storage access. A call through an exposed repository requires closing that API first. A public query, published view with an owner or purpose-built read copy can serve reports. A live query adds availability coupling. A copy needs reconciliation and a freshness limit. A direct join across private tables couples consumers to schema evolution even when read only.
- Share low-level infrastructure only if its semantics and lifecycle are stable across modules. Treat a **shared kernel** here as a deliberately co-owned small model. Require the same meaning, agreed change process and joint tests. Otherwise translate IDs and data at the contract. A common base entity, context or shared order enum can force unrelated teams to release together.

### Review an existing boundary

Keep the remedy at the level of the observed violation. For example, routing reads through a policy owner addresses a caller bypassing the rule. A cross-module transaction or concurrency protocol needs a separate requirement that the decision remain valid through another write. Omit that discussion for an ordinary lookup.

Account for every edge before proposing a new one. A public operation in an application assembly can be a valid contract, yet a reference to that assembly exposes its other public types. An infrastructure reference can expose storage and bypass that operation. Identify what is actually used. Remove the bypass, narrow the surface and specify who supplies the implementation.

For a build rule, enumerate the protected projects and their production assemblies. Check evaluated references as well as compiled dependencies. A declared dependency can be unused. A binary can be referenced outside the project graph. Allow only justified exceptions such as the host composing adapters. Verify the inventory itself and surface load failures so a missing assembly cannot silently pass. Exercise the forbidden business action through the real public entry point to verify the runtime rule.

### Decide how work crosses the boundary

| Requirement | Candidate | Failure to account for |
|---|---|---|
| Caller needs an answer now | Direct in-process contract. Accept a dependency and define rejection. | Two successful calls can still be two commits. If both must commit together, verify one actual transaction or redraw ownership. |
| Caller can show pending, recipient may be unavailable | Commit pending work with the change. A local job can read it directly. Relay an event only if required. | Latency, replays, schema compatibility, monitoring and unresolved work. Use a direct call if the gap buys nothing. |
| Several ordered steps with deadlines or compensation | An orchestrator records progress and owns retries and visible status [B7]. | Coordinator learns the sequence and becomes a change point. Keep local policy with each owner. |
| Independent reactions to an established fact | Choreography lets each subscriber decide what to do. | Harder to discover completion, ordering and cycles. Name who detects missing work. Use explicit coordination if all reactions must finish. |

For an **outbox**, commit the change and intent atomically, publish later and mark sent after acknowledgement. A crash between publish and mark repeats delivery. For an **inbox**, ensure unique identity and combine the local effect with completion, or store pending work then perform an idempotent transition. Inserting a seen marker before an unprotected effect can lose it. Both mechanisms cost durable records, cleanup, retry ownership and diagnosis. Neither ensures exactly one external effect. See [service](service.md) for the receiver.

Move an existing owner by routing one writer behind a contract, migrating other writers including jobs and checking for unauthorized access. Keep compatible reads during transition. When the rule forbids a project edge, introduce that edge to test enforcement [G6]. A separate export check earns its cost only if a permitted assembly could still expose a forbidden operation. Give an example of the leak before adding the check. The [procurement example](examples/Procurement/Guide.md) shows a smaller alternative to a bus.
