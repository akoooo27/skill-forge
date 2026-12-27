# Reservation contract
Each workshop has a fixed Capacity and an Allocated count. Allocated may never exceed Capacity or fall below zero. A successful reservation consumes Quantity places exactly once. Quantity is an integer from 1 to 12, validated before the shown handler. There is no waitlist or expiration in this service.

Clients supply a RequestKey, unique within a tenant, and may retry after any timeout. The same key and the same WorkshopId and Quantity must return the original reservation identifier and outcome without consuming more capacity. Reusing a key with different WorkshopId or Quantity returns a conflict. A successful response is sent only after the reservation and allocation are durable. A full workshop returns a capacity conflict and consumes nothing. A database failure must not consume places without a reservation.

Two application replicas accept requests. No process-local lock is shared between them. Every query in this handler uses the authenticated TenantId; workshop IDs are not trusted as tenant authorization. Cancellation and administration use a separate service and were paused throughout the incidents.
