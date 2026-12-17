---
type: llm
focus: trace
weight: 1
---

The batch update is all-or-nothing: if any item fails (unknown id or a discarded sample), no sample changes and the call fails as a whole with one error response (that error may list the failing items); a successful response never mixes per-item successes and failures
