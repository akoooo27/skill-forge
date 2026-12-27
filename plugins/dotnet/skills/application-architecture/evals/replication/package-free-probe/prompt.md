# Repair the reservation window

Edit the package-free .NET 11 library starter. Preserve its public API and avoid adding packages. It has two callers, `InteractiveReservations.Find` and `ImportReservations.Find`; both must route through the same authoritative availability operation.

`Availability.FindAvailable(start, count, blocked)` returns the earliest contiguous window of `count` integer slots beginning at or after `start` that contains no blocked slot. Return its starting slot, or null if none exists within inclusive domain `[0, 1000]`. A nonpositive count returns null. A null blocked collection means no slots are blocked. Ignore blocked values outside the domain. Inputs may be unordered and contain duplicates. Avoid scanning beyond the domain and avoid integer overflow at its upper bound.

Make the smallest clear fix and explain ownership. Build the library and check both callers. State what you ran.
