# Inventory API

gRPC service for stock levels, live since March 2025 (v1).

- `Protos/inventory/v1/inventory.proto` is published as the `Inventory.Contracts` NuGet package.
  14 partner companies generate their clients from it and update the package when we release.
- Two of those partners call the HTTP/JSON endpoints (gRPC JSON transcoding) instead of gRPC.
