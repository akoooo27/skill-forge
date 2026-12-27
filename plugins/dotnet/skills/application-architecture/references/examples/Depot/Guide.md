# Depot vertical slice example

Depot is a small console application for registering stock items, receiving stock, and fulfilling orders. `RegisterItem` is a simple feature. `FulfillOrder` is a related workflow that validates every line before committing any stock change.

## Migration path

The contract in `Depot.Tests` executes three stages. The legacy fixture keeps all workflows in one class. The bridge routes registration through the real new slice, sharing the old inventory during transition. Receiving and fulfillment still pass through the old admin service. Finally remove the service and legacy writers. The application project calls the three handlers directly. `DepotState` is shared storage with a narrow atomic fulfillment operation that protects the stock invariant.

The steps are original applications of [F3, F5, V1, V2 and B4](../../source-map.md). V1 groups code by feature. V2 lets each feature carry the amount of complexity it needs while keeping cross-feature dependencies small. B4 replaces behavior incrementally while preserving observable outcomes. The tests run the same success and rejection scenarios against all three stages, including the invariant that a rejected multi-line order changes no stock and stock never drops below zero.

The layout favors domain/workflow partitioning for the top-level organization, treats structure as a trade-off, and uses executable checks to protect important behavior. The shared state is an explicit compromise for the in-memory example. It is not a prescribed database design.

## Run

From this directory run the sample with `dotnet run --project Depot/Depot.csproj`.

Run the behavior contract with `dotnet test Depot.Tests/Depot.Tests.csproj`.

The parent `Directory.Build.props` supplies `net11.0`, nullable reference types, implicit usings, warnings as errors, and the xUnit test packages for `*.Tests` projects. The app has no package dependencies. The test project references only the app project and uses the parent xUnit setup.

## Limits and alternatives

This is a single-process teaching sample. Its in-memory state does not provide concurrency control, persistence, authentication, a web API, or distributed transaction handling. The atomic state operation stands in for a storage transaction. A production implementation would need to define those guarantees against its chosen persistence and hosting model.

Three slices are enough to show a simple feature and a more involved related workflow. A layered design could be reasonable for a small application with shared technical workflows. A modular monolith could keep stronger domain boundaries if the system grows. Splitting these features into services would add distributed-system costs that this example does not need.
