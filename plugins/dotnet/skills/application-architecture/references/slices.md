# Organize a change end to end

**Direct support** [V1] [V2]. Bogard describes rigid layer traversal and unnecessary abstractions in his experience. He groups a request's concerns together and minimizes dependencies between requests. He distinguishes commands from queries, allows different implementations per request and expects a team capable of recognizing when to refactor growing business logic. His article supplies no mandated library, folder layout, number of stores or ban on sharing.

## Derived application

Pick an operation with independent changes. Gather its request binding, authorization entry, validation, operation, persistence mapping, result and tests by following the call path. Mark pieces that change for a different business reason before moving anything.

| Original shipping examples | Keep local | Share deliberately |
|---|---|---|
| Estimate arrival | Projection, calendar lookup and returned range. Query the owning view directly when its schema is stable. | Only the cutoff rule if dispatch promises exactly the same date. |
| Register shipment | Validate address shape, translate input and save a new draft. | The record identity and allowed starting state. |
| Split shipment | Check remaining quantities, reserve child identities, update parent and children together. | One shipment decision for quantity conservation across split, allocation and cancellation. |

One project could contain `Features/Split/Endpoint.cs`, `SplitShipment.cs` and a sibling test in the test project. Route HTTP and import callers to the same split operation. Give the query no write dependency. If persistence uses an existing context, keep it local to its owner. Introduce a narrow operation such as `TryCommitSplit(expectedVersion, changes)` when concurrent saves or an unstable provider require it. A folder does not protect the invariant.

When a later operation consumes an earlier decision, make the handoff explicit even in a single assembly. For example, a label printer can consume a sealed parcel ID and packing revision. Keep edits with packing. The print operation can remember which revision it sent, reject a changed payload for the same request and flag an obsolete label for voiding. A local unique key prevents another local record. Check the printer's duplicate or lookup behavior before assuming a second physical label is impossible.

Two similar projections may change independently. Allow that duplication while semantics differ. When a single business rule is fixed in one feature and missed in another, move the rule and its tests to the state owner. Avoid one slice calling another's HTTP handler, reading its private model or importing its validators. A new feature reaching across modules should call the owning contract [G1]. Treat shared middleware for truly common transport work separately from business policy.

**Incremental adoption.** Characterize one existing endpoint. Move its private query and result together while keeping the URL and existing registration. Compare results and query count. Leave other endpoints on the old service. For a write, test state after rejection and race before moving its persistence. Remove the old path only after the last caller moves. Reconsider slicing if each change still modifies all slices or the team cannot maintain multiple approaches. [Depot](examples/Depot/Guide.md) exercises migration in one assembly.
