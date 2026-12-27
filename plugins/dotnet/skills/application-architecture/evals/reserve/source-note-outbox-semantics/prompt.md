Interpret the following internal architecture note for a .NET 8 service. Answer only what the note supports, then list the decision it leaves unresolved. Do not edit code, browse, or ask questions.

**Local note: Payments relay, revision 3 (review memo, 2024-02-12)**

> The API writes `PaymentAccepted` and an `IntegrationEvent` row in one SQL transaction. A relay polls rows whose `PublishedUtc` is null and publishes them to the broker. After the broker acknowledges, the relay updates `PublishedUtc`. If the update fails, the same event can be published again. Consumers are expected to use the event GUID as an idempotency key. The memo does not describe how two relay instances coordinate their polls. It also does not define broker retention, ordering between different events, or consumer transaction behavior.
>
> At the time of this memo, the production deployment had two relay instances. A dashboard showed “published” when `PublishedUtc` was set; it did not measure downstream processing.

A reviewer asks: “Does this prove that every accepted payment is processed exactly once, in order, and within one minute?” Give a short evidence-based answer: what guarantee the note does support, what it does not establish, and the narrowest safe interpretation of the dashboard. Avoid importing assumptions from other systems.
