# Implement a stock reservation feature

Implement the requested feature in the existing `Stock` library in this workspace. Edit the project files directly. Keep it a package-free .NET 11 library. Do not add a test project or external dependencies. Return a concise summary.

The library models a warehouse with integer on-hand and reserved quantities per SKU. Complete the public service that can receive stock and reserve stock. The API must be usable by a separate consumer without internal access or reflection. Use the exact public API shapes below (names, visibility, parameter and return types); you may add private helpers and internal implementation types.

```csharp
namespace Stock;

public sealed record StockLevel(string Sku, int OnHand, int Reserved);

public interface IStockLedger
{
    StockLevel? Find(string sku);
    void Save(StockLevel level);
}

public sealed class InMemoryStockLedger : IStockLedger
{
    // Existing implementation is supplied.
}

public sealed class StockService
{
    public StockService(IStockLedger ledger);
    public StockLevel Receive(string sku, int quantity);
    public StockLevel Reserve(string sku, int quantity);
}
```

Behavior: SKU comparison is ordinal and case-sensitive. SKU must be non-null/non-empty/non-whitespace; preserve its original spelling. Quantity must be positive. `Receive` creates a missing SKU at `(quantity, 0)` or adds to existing on-hand. `Reserve` on a missing SKU fails; on an existing SKU it succeeds only when `OnHand - Reserved >= quantity`, then increases reserved by quantity. Invalid SKU or non-positive quantity throws `ArgumentException`. Missing stock throws `InvalidOperationException`. Insufficient available stock throws `InvalidOperationException`. On every failure, ledger state must remain unchanged. Successful calls save exactly the resulting `StockLevel` once through the injected ledger and return that same value. Do not allow integer overflow to wrap; an overflow attempt throws `InvalidOperationException` without changing state. The library is intentionally single-threaded and in-memory; concurrent atomicity is not required.
