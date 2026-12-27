# Which boundary earns its cost?

Inspect callers, who defines valid changes, where the commit happens and which queries need to compose. Trace one successful operation and one failure through the proposed boundary. [A17, B30, B31]

- **Straightforward CRUD.** DbSet and DbContext already supply collection-like operations and a tracked unit of work. Keep a thin direct path when adequate. Retain an existing wrapper if it enforces scope, a domain rule or a meaningful isolation boundary. A pass-through layer that forces early enumeration or saves separately per entity deserves review.
- **Reusable reads.** If callers vary search, order or shape, try a query-specific method that preserves composition until execution. Compare generated SQL and public results before and after extracting it. A single simple read may need no abstraction. [B03, B39]
- **Complex changes.** Protect local invariants through methods, backing fields or value objects as appropriate. Check required navigations are loaded. Move coordination involving several records to a caller that can choose the save boundary. Count extra loads and methods introduced by encapsulation. [B11, B23, B30]
- **Events.** Trace whether handlers run before saving, inside a transaction or after an effect becomes durable. Identify which failures can still abort the change. Avoid hiding required ordering or replay hazards. [B29, B28]
- **Specialized reads.** Compare a narrow query first. Smith's progression through SQL functions, hand-written SQL and cached calculations trades implementation and update complexity for specific measured gains. A separate read store introduces synchronization and stale-read questions. Show the business tolerance and test lag before proposing one. Smith's Cosmos example does not establish relational guarantees for other stores. [B34, B35]

For a refactor, capture public results, order, tenant scope, number and timing of saves, error behavior and unaffected fields. Change the smallest boundary with a demonstrated defect. If the evidence supports keeping it, give the condition that would justify revisiting it.
