# What needs a separate deployment?

Structure, principles and trade-offs matter together [FA1]. Start from the operational unit that can actually work independently, including the store and mandatory synchronous dependencies [FA7]. A label on a diagram proves little.

## Compare on the same axes

The matrix synthesizes the cited style descriptions. Pick only credible candidates. Apply the same workload, correctness and security constraints to each, then compare change and test scope, fault isolation, throughput, release cadence, developer time, cost and who can operate the result. Reject options that need unavailable staffing or violate a hard constraint.

| Choice | What it buys | Liability and deciding evidence |
|---|---|---|
| Modular monolith [BM1] [FA18] | Local transactions and calls, one release and straightforward debugging. Domain interfaces can still isolate change. | Shared crash and scaling unit. Enforce module dependencies. Reconsider when unrelated work repeatedly blocks release or a distinct workload dominates costs. |
| Layered organization [FA10] | Protect domain rules from UI, transport and persistence changes. Can sit inside any deployment. | Trace a feature through layers. Remove pass-through work that protects no policy. Horizontal team handoffs can swamp small features. |
| Coarse domain services [FA13] | Release a few capabilities separately, potentially retaining relational joins on one server. | Shared migrations, contention and recovery. Prove schema compatibility and restricted writes, state the remaining common failure domain. |
| Independently deployable services [BM2] [FA17] | Distinct owners can release, secure or scale capabilities separately when contracts and state permit. | Network failure [FA9], more test combinations, repeated infrastructure and on-call. Demonstrate an independent change and failure containment before claiming either. |
| Event-driven collaboration [FA14] [BM11] | Decouple reactions in time and support new consumers or bursts. Compatible with other rows. | Delayed visibility, replay, tracing, schema and workflow ownership. Price the backlog and explain pending results. |

Special cases can be smaller. A sequence of independent transformations may need a local pipeline [FA11]. A stable core with customer-specific algorithms can use plug-ins [FA12] if the contract, versioning and trust model hold. A separate process can be justified from day one by hard isolation, compliance or incompatible availability demands.

## Resolve a close choice

Use a representative change, traffic peak and dependency loss as trials. If splitting would leave shared writes, synchronous chains and lockstep upgrades, it buys little independence [BM1]. A central reusable function can spread changes across consumers [FA16]. Check [boundaries](boundaries.md) before adopting a platform. State what would reverse the decision, such as observed release queues despite modularization, measured savings from isolating hot work, or repeated blast-radius violations. Include the one-time move, duplicated capacity and ongoing owner in the comparison.
