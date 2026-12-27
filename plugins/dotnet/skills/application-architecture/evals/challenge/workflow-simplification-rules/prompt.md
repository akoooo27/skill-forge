# Case: Simplifying an approval workflow

A .NET application has a four-step purchase approval workflow: requester submits; manager approves; finance checks budget; procurement issues a purchase order. The team proposes replacing it with one `ApprovePurchase` endpoint that marks a request approved and immediately sends it to procurement.

The business rules are fixed:

- A requester cannot approve their own purchase.
- Purchases over $10,000 need both manager and finance approval.
- A budget rejection must leave an auditable reason and must not create a purchase order.
- Repeated requests and retries must not create duplicate purchase orders.
- The UI may change, but these rules and the audit history must remain observable.

The current implementation has separate endpoints and tables for every step, and the team wants fewer concepts to maintain. In no more than 400 words, propose a simpler design boundary and flow. Say which concepts can be collapsed, what state or checks must remain explicit, and how the design prevents duplicate external procurement requests. Do not add new business rules.
