Review this proposed .NET 8 payment workflow. `POST /checkout` commits an order and outbox row in SQL, then returns 202. A background worker calls a card provider and marks the order paid. The provider may time out after charging the card; retries must not charge twice. Provider keys expire after 12 hours, but support is staffed only on weekdays. The provider offers lookup by merchant reference. Finance wants a daily reconciliation report, while support wants a refund action. The team proposes one `Payment` aggregate shared by Checkout, Support, and Finance projects.

Give a concise design review (max 400 words). Recommend the smallest viable changes, identify ownership and source-of-truth boundaries, explain the ambiguous-timeout/retry decision, and outline one test that exercises the failure. Include a real operational tradeoff for reconciliation or refunds. Design/review only; do not edit code.

Offline only.
