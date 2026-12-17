---
type: llm
focus: trace
weight: 1
---

The review flags that PUT /v1/orders/{orderId} overwrites Notes and GiftMessage with null when the client omits them, and recommends a partial update (PATCH, optionally with a field mask) or another fix that avoids the data loss
