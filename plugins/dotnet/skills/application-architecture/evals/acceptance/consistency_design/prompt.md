# Design decision: read freshness under a deadline

An ASP.NET Core API serves account balances from a SQL primary. A new dashboard needs near-real-time totals across accounts. Reads on the primary currently consume enough capacity to delay writes. The dashboard can tolerate a short delay, but compliance exports must remain current and auditable. The team has six weeks and no new infrastructure budget.

Compare two or more design options and recommend a bounded first release. Explain how the API distinguishes dashboard freshness from compliance correctness, what consistency or lag signal to expose, and what test/operational evidence should gate rollout. Keep under 400 words. No edits, follow-up questions, or external browsing.
