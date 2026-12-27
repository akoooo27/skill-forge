# Choose per use case

Ask which rule is hard to change correctly, how complex the data is, and what history has to prove. Keep the current solution if it handles the observed cases well. CRUD describes operations. Khononov's four implementation patterns address how to implement behavior [K9] [K10].

| Evidence | Least structure worth considering | What would change the choice |
|---|---|---|
| Edit, display, validate fields, enforce a unique code | Existing CRUD and a store constraint covering every writer. Translate conflicts for the caller. | A multi-step operation needs one success or failure. |
| Straightforward processing across several writes | One transaction script per operation. Keep the check and write atomic. | Repeated data access becomes difficult, or the same decision drifts between scripts. |
| Simple rules, intricate structures and persistence mapping | Active Record if the project already gives records persistence operations. Keep orchestration small. An ORM alone does not establish this pattern. | Interacting rules are leaking into many callers. Persistence coupling impedes behavioral change. |
| Interdependent decisions across a lifecycle | Domain Model with named transitions and explicit invariant owners. Start with the smallest cluster of rules that changes together. | The sequence of past decisions itself becomes authoritative. |
| Reconstruct past state or derive new views from exact business transitions | Consider an Event-Sourced Domain Model. Compare with retaining only the specific immutable evidence needed. | If one historical receipt answers the question, prefer that cheaper option. |

Example of justified simplicity. An administrator renames a depot code. An update and a unique constraint on organization plus canonical code can protect the rule even for imports. Specify canonicalization and resolve existing collisions first. Verify a conflicting import is rejected while a different organization can reuse the code. A requirement to merge depots while preserving historical allocations introduces a different decision. Model that operation separately. A catalog query can remain a projection beside a rich write model.

## When history changes the model

Khononov explicitly recommends event sourcing for money, consistent audits or deep behavioral analysis [K10]. Here that triggers a comparison [qualifications](beyond-the-books.md). Ask what questions must be answered, for which instants, at what cost. A decision receipt can preserve inputs, rule version, outcome and effective time in the committing transaction. Run old and new calculations side by side without applying effects twice. Reconcile differences before switching. A change log of mutable rows may lose intent.

With event sourcing [K11], fold ordered facts into state, decide, append new facts only at the expected stream version. Resolve conflicts against fresh state. Keep replay deterministic and free of live side effects. Plan for schema evolution, rebuild time, retention, snapshots if measured, and projection lag. A stream per independent request cannot serialize a shared constraint. CQRS separates write and query models and carries synchronization costs. Publishing notifications alone does neither.
