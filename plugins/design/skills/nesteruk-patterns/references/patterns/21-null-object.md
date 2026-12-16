# Null Object (ch21, pp. 343–351)

**Intent in the book.** When an interface forces you to supply functionality you do not want (e.g. logging), pass a no-op implementation instead of `null` (pp. 343, 347). The chapter frames it as an API design question: what can we assume about the objects we depend on (Summary, p. 351)?

## Use it when

- A dependency is required by a constructor or method but you want none of its behaviour (p. 343).
- You do not own the consuming code, so you cannot make it tolerate `null` (p. 347).
- You cannot tell whether the consumer tolerates `null`, and nothing documents it: passing `null` is unsafe (p. 347).

## Do not use it, or use something lighter, when

- You own the consumer: the book's least intrusive fix is a nullable virtual proxy, a wrapper that forwards with `?.`, plus an optional constructor parameter whose default is named `NoLogging` (p. 346).
- With nullable reference types enabled, the type system already states which references may be null (p. 351).
- The consumer uses the dependency's **fields** or the **return values** of its non-void methods: a no-op implementation breaks down; "you are in real trouble" (p. 351).
- You were going to build a dynamic (DLR-based) null object: high cost, not a singleton; prefer hand-written or generated null objects (pp. 349–351). It also needs the ImpromptuInterface package, which the skill does not add unasked.

## Forms the book shows

| Form | What it is | Book's stance | Pages |
|---|---|---|---|
| Intrusive approaches | `?.` everywhere, abstract class instead of interface, `Option<T>` | Break OCP; many edits | 345 |
| Nullable virtual proxy | `OptionalLog : ILog` forwarding with `?.`; consumer wraps what it gets | "the least harmful" when you own the consumer | 346 |
| Null object | `sealed class NullLog : ILog` with empty methods | The pattern proper | 347 |
| Null object singleton | One lazy instance exposed as `ILog.Null` (private nested class in the interface) | "completely reasonable"; an abstract class would be more intuitive | 348–349 |
| Dynamic null object | `Null<T> : DynamicObject` adapted to `T` | Many disadvantages | 349–351 |

## Pitfalls the book names

- Seal the null object: inheriting from a do-nothing class is pointless (p. 347).
- Separate instances make no sense: share one, and don't expose the null type directly (p. 348).
- A static member inside an interface surprises most C# developers (p. 349).

## Neighbours

- **Proxy / Decorator**: the nullable virtual proxy is "a proxy/decorator over a log where the underlying is allowed to be null" (p. 346). See `../neighbours.md` §11.
- **Singleton**: a null object is a natural singleton (pp. 348–349); `EventArgs.Empty` is "a singleton null object" (ch22, footnote p. 359).
- **Visitor**: null objects can interact with visitors (ch26, p. 443).

## Minimal implementation

Null object singleton, rewritten from pp. 347–348. C# 10 (static and nested members in interfaces need C# 8+).

```csharp
public interface ILog
{
    void Info(string message);
    void Warn(string message);

    public static ILog Null => NullLog.Instance;

    private sealed class NullLog : ILog
    {
        public static readonly ILog Instance = new NullLog();

        private NullLog() { }

        public void Info(string message) { }
        public void Warn(string message) { }
    }
}

public sealed class Account
{
    private readonly ILog _log;

    public Account(ILog log) => _log = log;

    public int Balance { get; private set; }

    public void Deposit(int amount)
    {
        Balance += amount;
        _log.Info($"Deposited {amount}, balance is now {Balance}");
    }
}

public static class NullObjectUsage
{
    public static int Demo()
    {
        var account = new Account(ILog.Null); // no logging, no null checks
        account.Deposit(100);
        return account.Balance;
    }
}
```

Nullable virtual proxy, rewritten from p. 346, for when you own the consumer.

```csharp
// continues
public sealed class OptionalLog : ILog
{
    private readonly ILog? _impl;

    public OptionalLog(ILog? impl) => _impl = impl;

    public void Info(string message) => _impl?.Info(message);
    public void Warn(string message) => _impl?.Warn(message);
}

public sealed class OwnedAccount
{
    private const ILog? NoLogging = null;
    private readonly ILog _log;

    public OwnedAccount(ILog? log = NoLogging) => _log = new OptionalLog(log);

    public void Deposit(int amount) => _log.Info($"Deposited {amount}");
}
```
