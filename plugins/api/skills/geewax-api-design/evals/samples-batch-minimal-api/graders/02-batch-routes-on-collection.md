---
type: llm
focus: trace
weight: 1
---

Both new batch routes are mapped on the samples collection with a literal path segment `samples:batch...` (for example "/v1/labs/{labId}/samples:batchGet"), not as a group-relative ":batch..." route that would answer at /samples/:batch...
