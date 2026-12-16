# Façade (ch11, pp. 205–218)

**Intent in the book.** Put a simple interface in front of one or more complicated subsystems (Summary, p. 218). "Whenever we encounter a situation where a complex interaction of different parts is required for something to get done, we might want to put it behind a façade" (p. 206). .NET's example: `WebClient.DownloadString(url)` over `WebRequest`, credentials, response, stream and `StreamReader` (pp. 205–206). The façade is "essentially a wrapper class that hides all these implementation details" (Magic Squares, p. 208).

## Use it when

- Getting something done requires a complex interaction of several parts or types (p. 206).
- The low-level API needs code most developers would have to look up (p. 206).
- Clients handed the subsystem classes "would really struggle to operate them correctly" (p. 208).
- Initialization needs many settings but a sensible default exists for the common case (Where's the Façade?, pp. 214–216).
- Switching families of container registrations means rewriting configuration: group them in modules, "de facto façades" (IoC Modules, pp. 216–217).

## Do not use it, or use something lighter, when

- The subsystem is simple: a proper façade is for "super-complicated systems that actually warrant a façade" (p. 206). The chapter states no explicit rule beyond this.
- .NET already ships a façade for the job, as with `WebClient` (p. 206). (That `HttpClient` replaces `WebClient` in current .NET is the skill's note, not the book's.)
- One existing class must satisfy an interface your code requires: that is an Adapter (see `../neighbours.md` §3).

## The design rules the book follows

- **Keep the low-level API reachable.** `WebClient` leaves `System.Net` available for credentials and other fine-tuning (p. 206); the console can still be configured viewport by viewport (p. 216). Advanced users can customize internals (Summary, p. 218).
- **Offer layered entry points**: full control, a constructor with a few sensible parameters, and a parameter object with defaults (pp. 215–216).
- **Allow customization without losing defaults**: a generic method whose type parameters default through a non-generic overload, because C# lacks default generic arguments (pp. 209–210).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Wrapper class | One class coordinating several subsystems behind one call | Complex multi-part interaction | The pattern | 206–209 |
| Customizable façade | Generic method with subsystem type parameters plus a non-generic default overload | Advanced users swap a subsystem | "the only way" to have defaults and customization | 209–210 |
| Layered entry points | Low-level API, simple constructor, parameter object with defaults | Many settings, common defaults | Shown with the trading console | 214–216 |
| IoC module | Autofac `Module` grouping registrations | Swapping families of registrations | Recommended over rewriting registrations | 216–217 |

## Pitfalls the book names

- Without a façade, clients write a lot of code they would need to look up (p. 206).
- Hard-coded container registrations rewritten to switch configurations: "rewriting code is not a robust approach" (p. 217).

## Neighbours

- **Adapter**, **Decorator**, **Proxy**: no chapter compares them with Façade. See `../neighbours.md` §3.
- **Abstract Factory**: IoC modules replace the ch4 abstract factory example (pp. 216–217).
- **Parameter Object** (ch1, pp. 20–21) is one of the façade's entry points (p. 215).

## Minimal implementation

Wrapper over cooperating subsystems that stay public, rewritten from Magic Squares (pp. 206–209). C# 10.

```csharp
public sealed class InventoryService
{
    private readonly Dictionary<string, int> _stock = new() { ["BOOK"] = 3 };

    public bool TryReserve(string sku, int quantity)
    {
        if (!_stock.TryGetValue(sku, out int left) || left < quantity)
        {
            return false;
        }

        _stock[sku] = left - quantity;
        return true;
    }
}

public sealed class PaymentService
{
    public string Charge(decimal amount) => $"PAY-{amount:0}";
}

public sealed class ShippingService
{
    public string Schedule(string sku) => $"SHIP-{sku}";
}

// The façade: one call for the common case; subsystems remain usable on their own.
public sealed class OrderFacade
{
    private readonly InventoryService _inventory;
    private readonly PaymentService _payments;
    private readonly ShippingService _shipping;

    public OrderFacade(InventoryService inventory, PaymentService payments, ShippingService shipping)
    {
        _inventory = inventory;
        _payments = payments;
        _shipping = shipping;
    }

    public string? PlaceOrder(string sku, int quantity, decimal amount)
    {
        if (!_inventory.TryReserve(sku, quantity))
        {
            return null;
        }

        string payment = _payments.Charge(amount);
        string shipment = _shipping.Schedule(sku);
        return $"{payment}/{shipment}";
    }
}
```
