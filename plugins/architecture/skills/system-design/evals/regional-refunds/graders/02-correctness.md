---
type: llm
focus: trace
weight: 1
---

Defines the immutable refund intent and stable provider key and account across delivery and replay, including support for distinct partial refunds on the same order. Bounds retries using recoverable timing evidence that keeps them inside the original deduplication window. Holding ambiguous sends when timely arrival cannot be established earns full credit for the retry decision.
