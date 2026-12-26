---
type: llm
focus: trace
weight: 1
---

Use an atomic commit and a unique terminal ticket identity so concurrent retries return the original result for a matching digest and 409 for a mismatch.
