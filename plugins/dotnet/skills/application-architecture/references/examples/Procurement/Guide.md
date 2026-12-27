# Procurement example

This example shows a host coordinating two modules through public operations. Purchasing owns purchase orders and its outbox. Receiving owns receipts and its inbox. Neither module references the other. `Procurement.Host` references both and translates the published order fact into Receiving's intake contract.

## Decisions

- **G1 — module facade and ownership** `PurchasingModule` and `ReceivingModule` are public facades. Their stores and records are private implementation details. Each module changes only its own order or receipt state.
- **G4 — communication** Purchasing records a `PurchaseOrderPlaced` fact with its order. The host polls pending facts and calls Receiving's public `Receive` operation. The workflow is eventually consistent because those writes happen separately.
- **G5 — outbox and inbox** The producer marks a message published only after the receiver call succeeds. Receiving stores the event identity and receipt together. Repeating an identical delivery returns the existing receipt. Reusing an event identity with changed order data fails. An interruption after the receiver write and before the producer mark replays safely through the inbox.
- **G6 — tests** Tests call public module operations and cover idempotent requests, changed replays, delivery failure and recovery, and the crash window between receiver write and producer mark.

## Run it

From this directory run both commands.

```sh
dotnet test Procurement.Tests/Procurement.Tests.csproj
dotnet run --project Procurement.Host/Procurement.Host.csproj
```

## Limits and alternatives

A lock per module serializes version 1 writes in one process. A receipt here acknowledges the order message, not physical stock arrival. A new event ID for an already received order is rejected before any inbox insert. These original choices illustrate the [mapped evidence](../../source-map.md). The stores are in-memory so the example makes ownership and replay behavior easy to see. Process restart loses all orders, outbox rows, inbox rows, and receipts. A production implementation would replace each private store with that module's own database and use one local transaction for aggregate plus outbox, and inbox plus receipt. It would also need concurrency-safe claims, retry policy, observability, and operational handling for poison messages.

The host poller is one simple integration choice. A shared in-process event bus would reduce host mapping code but add runtime coupling. A durable broker could distribute work across processes but would still require outbox publication and idempotent consumers. Synchronous calls could provide immediate results but would couple availability and timing across modules.

The project graph keeps module references separate. The [boundary checks](../../../scripts/boundaries.py) fail if Purchasing references Receiving or Receiving references Purchasing. The `Procurement.Tests` project references both modules to test behavior through their public facades. It does not need access to internal stores.
