# Claim contract

A successful claim must create exactly one receipt and reserve that number of seats. For every workshop, the committed receipt total and ReservedSeats must agree, and neither may exceed Capacity. This endpoint is the sole writer of claims and ReservedSeats. Capacity stays fixed after the first claim. Workshops are archived without deleting their rows.

The same key, workshop, and seat count must replay Success for a committed receipt, even after the workshop fills. Reusing a committed key with a different seat count returns KeyConflict. Keys only bind to successful claims. Keys are already canonicalized and length-validated by the HTTP layer using the same equality rules as the database. Full and Missing remain distinct responses. SQL Server has the FK and a unique nonclustered index named UX_Claims_WorkshopId_RequestKey. The Workshop mapping and schema have no concurrency token or capacity constraint.

Clients retry on network failure using the same key. The transient retry strategy is enabled. An application transaction must run as a unit under the configured execution strategy. The database may commit before the client receives the commit acknowledgment.

Operations can pause claims for an affected workshop. Confirmed receipts cannot be canceled or have their seat count changed by an automated repair. Operations owns decisions about honoring excess claims or arranging alternate seats.
