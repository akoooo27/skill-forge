---
name: dotnet-performance
description: Use when implementing or reviewing C# and .NET code that processes data or performs I/O, even without a speed request. Covers imports, parsers, transformations, collections and lookups, HTTP endpoints, background workers, files, hot business operations, async code, CPU, memory, latency, regressions, benchmarks and comparisons of C# implementations. Skip documentation-only edits, naming and formatting, unrelated languages, pure architecture decisions and tasks with no meaningful implementation or performance choice.
---

# .NET performance

Deliver the requested change or answer. Make ordinary code efficient on the first pass. Keep a sound implementation when extra machinery buys no required outcome. Use this guide independently of other plugins.

## While implementing

1. Check the project, applicable build imports, SDK pin, target frameworks, language, dependencies, deployment and nearby tests. Respect existing conventions and the oldest supported path. A newer installed SDK alone cannot authorize a new API, package, language switch or target change.
2. Trace **one operation** from input to consumed result. Estimate rows × repeated work, bytes copied or held live, calls across boundaries and simultaneous operations. Use actual sizes and frequency where available. If missing, pick a simple reversible default and name only assumptions that matter.
3. Fix the contract first. Preserve equality and culture, duplicate policy, ordering and ties, nulls, empty and invalid inputs, overflow, snapshot time, side effects, exception timing, cancellation and who owns each resource. Check whether a sequence can replay and whether a query runs remotely.
4. Remove obvious waste. Filter and project at the source when semantics allow. Replace repeated scans at scale with one suitable index, a full sort for one winner with a selection, or a temporary list for an aggregate with one pass. Use a single lookup when retrieving a value. Reuse framework operations. Await real I/O and bound outstanding work. Keep clear LINQ and small scans when they fit.
5. Implement and check the result. Build for the affected targets and exercise relevant boundaries, including failure and cleanup. For routine work report the change, checks and any gap briefly. Skip the optimization lecture, new profiling infrastructure and speculative rewrites.

## How far to go

- **Everyday.** Eliminate evident redundant work at comparable clarity. An equivalence test and work count usually suffice. Fewer lines can hide a sort or thousands of remote calls.
- **Workload dependent.** For indexing, streaming, caching, batching, spans or a different iteration strategy, compare setup and steady cost, hit rate, peak live data and latency. Measure when the winner depends on constants, distribution or contention. Count setup at its real frequency.
- **Advanced.** Require a demonstrated bottleneck or explicit demanding budget. Before pooling, stack allocation, byrefs, custom codecs, SIMD, unsafe access, lock-free state or GC tuning, explain the expected gain, safety invariant, maintenance cost, fallback and verification. In the handoff, mention the main cost the change adds or shifts, including cleanup. Keep a simple reference path. Reject extra complexity if benefit is uncertain or immaterial to the goal. Zero allocation can still mean high retention or wasted CPU.

## Choose the response

- **Review only.** Leave files untouched. Rank concrete issues by likely impact. Give file and line or symbol, triggering workload, cost, consequence, confidence, smallest safe fix and a discriminating check. Separate observations from hypotheses. Distinguish API guarantees from fast paths that depend on the runtime, configuration or input type.
  - **If recommending no change**, explain why the code fits and address the costs of any proposed alternatives. Omit unsolicited rewrites. End with one concrete workload change and the measurement that would justify revisiting the decision.
- **Optimize.** Define the user-visible metric and baseline. Look for excess calls and asymptotic work before tuning instructions. Change one dominant cost, retest behavior, repeat the same workload and check displaced cost. Stop when the goal is met or the evidence runs out.
- **Investigate.** Choose competing explanations and the least intrusive signal that separates them. A counter is a clue. Connect it to a stack, wait, allocation site or root before assigning cause.
- **Compare or advise.** Give the choice first, why it fits and what would reverse it. Distinguish observed results from expectations. Never infer a service speedup from isolated timings or invent a measurement.

## Read only what the decision needs

For routine work, use this entry alone unless a decision remains open. Start with the closest guide and follow another link only for a material gap.

- [Algorithms, collections and LINQ](references/collections.md) for indexing, one-pass queries, comparer and enumeration traps.
- [Text and serialization](references/text.md) for parsing, formatting, UTF-8, regex and JSON boundaries.
- [Memory and types](references/memory.md) for copies, GC, roots, pools and ownership.
- [Async and application I/O](references/io.md) for queues, HTTP streaming and deadlines, persistence, logging and caches.
- [Runtime and version choices](references/runtime.md) for .NET 9–11, JIT, deployment and hardware-specific paths.
- [Measurement](references/measurement.md) for tool selection, experimental design and regression decisions.
- [Evidence map](references/source-map.md) for attribution and version checks. [Runnable examples](examples/README.md) for isolated practice. Neither is a prerequisite for normal coding.
