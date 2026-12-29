---
name: dotnet-concurrency
description: >-
  Design, implement, review and troubleshoot asynchronous,
  concurrent and parallel C#/.NET code. Use for task coordination,
  shared mutable state, synchronization, race conditions, deadlocks,
  thread safety, cancellation, concurrent collections, bounded
  parallelism, Channels, asynchronous streams, producer-consumer
  pipelines, background workers and graceful shutdown. Choose
  appropriate execution and synchronization models, establish task
  ownership, preserve correctness under competing execution schedules
  and verify failure and cancellation behavior. Skip routine sequential
  async code, performance-only optimization, database concurrency,
  HTTP retry policies and distributed message delivery unless they
  involve an independent in-process concurrency problem.
---

# .NET concurrency

Start with one observable promise. **Can two callers both reserve the last seat?** Trace who shares the seat, where each decides and what each returns. A lock around the decrement still lets both callers pass an earlier check. Put the check and change under one owner, and test the two responses as well as the final count.

When a workspace or evidence packet is supplied, inventory it and read the relevant source, logs and instructions before claiming anything is missing. Respect inspection limits. For a self-contained question, answer directly. Keep advice and investigation read-only unless changes are requested. Put temporary reproductions outside the project.

## Match the request

- **Design** — State the contract and material assumptions. Compare the simplest viable choices on the same workload and failure schedule. Give a decision, its cost and a concrete verification schedule with expected outcomes, even if sequential wins.
- **Implement** — Inspect local instructions, callers, build imports, target frameworks, language, resolved packages, hosting, lifetimes and tests. Keep supported targets. Patch the smallest coherent path including its exits. Build and exercise the affected behavior. Report actual results and gaps.
- **Review** — Stay read-only unless edits were requested. Rank actionable findings by impact. For each give file and line or exact symbol, violated promise, feasible sequence, observable harm, smallest correction and regression check. Preserve adequate protection. State what rules out a suspected race or what evidence is missing.
- **Troubleshoot** — Separate observations, hypotheses and demonstrated causes. Give a competing explanation, the next distinguishing observation, safe mitigation and durable correction. For a hang, end with a controlled regression under an external watchdog and a production recovery signal such as backlog clearing at comparable load. Respect access limits. Prefer existing, read-only evidence.

## Try to break the operation

Use only the checks that affect the answer. For a local question, one interleaving and a focused correction can suffice.

1. **Find genuine independence.** Keep dependent effects sequential. Prefer immutable snapshots, partitions or one owner. Await I/O directly. Reserve CPU parallelism for independent work. Follow the actual delegate type and returned task through the final effect.
2. **Mark the decision.** Identify the indivisible transition and how readers see it. Check every alias, caller, instance and reentrant callback. Try two stale reads, an inline completion and a late result arriving after replacement. Draw who waits for whom, including permits, a dispatcher and full queues.
3. **Bound admission.** Count active work, pending callers, buffers, ordered results and bytes across all instances and nested calls. State what waits, is rejected or can be lost when full. A semaphore inside one task per item limits holders only.
4. **Follow each exit.** Track work from admission, even before a delegate returns its task. Trace borrowed inputs and outputs to last use. Try a partial start, a fault with a blocked sibling, cancellation before acquisition or after commit, and failing cleanup. Signal before joining, including joins hidden in disposal. Separate each caller’s wait from the operation. Who preserves the cause and observes **all** faults if everyone leaves? Inspect task status. A fault can throw a cancellation exception.
5. **Close and verify.** Fence new admissions, decide the fate of accepted work, join or explicitly transfer survivors with their resources, then dispose. Force the suspect schedule with gates and a watchdog. Verify effects, remaining work and released capacity under success, failure, cancellation and stop. A passing stress run cannot prove safety.

## Read only what changes the decision

| Decision | Guide |
|---|---|
| Will code run inline, on a dispatcher or in the pool? Which task represents completion? | [Execution and callbacks](references/execution.md) |
| Partial start, shared waiters, fault or cancellation, expired deadline? | [Task ownership and cancellation](references/ownership.md) |
| Atomic transitions, snapshot identity, cache replacement or permits? | [Shared state and synchronization](references/state.md) |
| How to limit work, preserve order, coordinate writers or end enumeration? | [Bounded processing and channels](references/pipelines.md) |
| How does a worker start, drain and handle overlapping stop calls? | [Hosting and shutdown](references/hosting.md) |
| Which schedule or diagnostic would distinguish the causes? | [Investigation and verification](references/diagnosis.md) |

Use the [source map](references/source-map.md) for attribution and version checks and the optional [.NET 11 lab](examples/README.md) for executable schedules. Normal work needs neither tools from this plugin nor external sources.

## Scope

Handle the independent in-process issue in a mixed request and name the boundary. A per-process gate can protect a local cache. It cannot settle a database conflict or guarantee delivery. Leave performance measurement to `performance:dotnet-performance`, provider conflicts to `persistence:efcore-data-access`, HTTP retry decisions to `resilience:dotnet-http-resilience` and durable messaging to `messaging:wolverinefx`. Project dependencies belong to `dotnet:application-architecture`, distributed topology to `architecture:system-design`, general test design to `testing:khorikov-testing` and business rules to `ddd:domain-modeling`. All companions are optional. Skip unrelated work even when a method happens to be async.
