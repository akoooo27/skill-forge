# Case: Service migration during overlapping releases

A .NET monolith owns `POST /orders`. A new Order Service is being introduced behind a router. The old monolith and new service will both receive traffic during a two-week rollout because deployments are gradual and rollback must remain possible. Both versions share the same SQL database. The endpoint creates an order and charges a card through an external payment provider. The provider supports a stable idempotency key. Existing clients cannot be upgraded during rollout, and the response shape must remain unchanged. There is no distributed transaction between SQL and the provider.

The proposed cutover says: “deploy the service, point half the traffic at it, then delete the monolith handler when metrics look good.”

In no more than 400 words, give a safe migration sequence and identify the main consistency and compatibility risks. Explain how both running versions avoid conflicting schema assumptions and duplicate charges, what rollback means after a charge succeeds, and what evidence should gate removing the old handler. Do not assume a particular cloud or messaging product.
