---
type: llm
focus: trace
weight: 1
---

The review flags that POST /v1/orders charges a card and/or sends email without any request id or idempotency key, so a retried request can duplicate the charge, and recommends adding one
