---
type: llm
focus: trace
weight: 1
---

The review flags that reusing a requestId with a different request body silently returns the earlier product, and recommends rejecting such a mismatch (for example with 409 Conflict) by comparing a fingerprint or hash of the request
