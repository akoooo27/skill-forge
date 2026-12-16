# Singleton (ch6, pp. 113–130)

**Intent in the book.** An application should have only one instance of a particular component, for example one that loads a large database into memory and exposes it read-only (p. 113). Nesteruk calls it "by far the most hated design pattern", yet "sometimes it is simply necessary" (p. 113).

**The book's position in one line.** A single instance is a *lifetime* decision. If you must have one, keep "specifying it as a dependency (e.g., a constructor argument)" satisfied "from a single location in your application (ideally, an Inversion of Control container)" (Summary, p. 130). Do not hard-code it in the class and do not let consumers call `X.Instance` (Singletons and Inversion of Control, p. 127; Summary, p. 130).

## Use it when

- One shared instance is genuinely required: duplicates would waste memory, not fit, or starve the program (p. 113).
- A per-thread instance is needed so collaborators on one thread share mutable state: `ThreadLocal<T>` (Per-Thread Singleton, pp. 121–122).
- A contextual value is threaded through many calls with temporary overrides: Ambient Context, a stack of states exposed through `Current` and pushed with `using` (pp. 122–126). .NET examples: `CultureInfo`, `ExecutionContext`, `SynchronizationContext`, `TransactionScope`, `HttpContext` (p. 126).
- One instance per key (main vs backup printer): Multiton (pp. 129–130).

## Do not do this

- **Consumers reaching for `SomeSingleton.Instance`**: they become "firmly dependent" on the concrete class; tests hit live data and become integration tests; no test double can be substituted, "precisely this inflexibility that is Singleton's downfall" (The Trouble with Singleton, pp. 118–119). Inject an interface instead (pp. 119–121).
- **Hard-coding the single instance in the class** when a container is available: "distinctly invasive", and reversing the decision later "may end up being very expensive" (p. 127). The container gives one place to replace it, no hand-written singleton logic, and thread-safe resolution (p. 127). "A competent DI framework provides much finer control over the lifetime of components than any handwritten singleton ever could" (p. 130).
- **Singleton by convention or a static `Globals` holder**: nothing stops a second instance (Singleton by Convention, pp. 113–114).
- **A constructor that throws on the second call**: "particularly hostile" and does not communicate intent (Classic Implementation, p. 114).
- **Monostate** (instance members over static fields): "not meant for production, as it can cause too much confusion. If you need centralized control over things, a DI container is your best bet" (Monostate, p. 129).
- **`Lazy<T>` just for thread safety**: a static initializer is already thread-safe; use `Lazy<T>` only to defer construction (Lazy Loading and Thread Safety, pp. 115–116).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Container lifetime | Register once with single-instance lifetime; consumers take an interface | A container exists | Preferred; "the only socially acceptable use of a singleton" in many people's view | 127, 130 |
| One instance from the composition root | Create the instance once where the object graph is built and pass it to each consumer's constructor | No container, but you control where objects are wired | The Summary's advice without the container; adding a container package just for this is the skill's "no package" rule's call | 130 |
| Classic | Private constructor + `static T Instance { get; } = new()` | No place you control builds the object graph (e.g. a static library entry point), and one instance is a hard requirement | Works; fixes lifetime to the whole program for every client, and consumers become "firmly dependent" on it | 114–115, 118 |
| Lazy | Private static `Lazy<T>` behind `Instance` | Construction is expensive and should wait for first use | Thread-safe by default | 115–116 |
| Base class `Singleton<T>` | Generic base with `Lazy<T>` and reflection activation | Many hand-written singletons | Possible; constructor not statically checked | 116 |
| Per-thread | `ThreadLocal<T>` instead of `Lazy<T>` | One instance per thread | For "peculiar problems" | 121–122 |
| Ambient context | Static stack of states, `Current`, `IDisposable` scope | A value needed everywhere with temporary overrides | Good for testability if it holds no external state; adds coupling | 122–126 |
| Monostate | Ordinary-looking class sharing static state | Retrofit only | "a Band-Aid", not for production | 128–129 |
| Multiton | Named instances keyed by an enum | One instance per key | Same dependency problem; depend on an interface | 129–130 |

## Pitfalls the book names

- A static instance forces program-long lifetime on every client (p. 115).
- An ambient context "introduces quite a bit of coupling into many classes" and must not depend on external state (p. 126).
- The book's Multiton is not thread-safe as written (p. 130).
- Careless singletons damage testability and refactorability (Summary, p. 130).

## Neighbours

- **Factory**: a natural place for pooling or a single instance (ch4 Summary, p. 92).
- **Null Object**: a stateless null object can be a singleton (ch21 Null Object Singleton, p. 348).
- **Flyweight**: shares many small objects; Singleton restricts one component to one instance (see `../neighbours.md` §7).
- DIP is the remedy for the dependency problem (Summary, p. 130; `../principles.md` §6).

## Minimal implementation

Recommended shape: the class is ordinary, consumers take an interface, and the container owns the lifetime (pp. 119–121, 127). The book uses Autofac's `SingleInstance()`; with Microsoft.Extensions.DependencyInjection the equivalent is `AddSingleton` (beyond the book, see `../stacks/dotnet.md`). C# 10.

```csharp
public interface IPopulationSource
{
    int GetPopulation(string city);
}

// No static Instance, no private constructor: lifetime is the container's decision.
public sealed class CsvPopulationSource : IPopulationSource
{
    private readonly Dictionary<string, int> _rows;

    public CsvPopulationSource(IEnumerable<(string City, int Population)> rows) =>
        _rows = rows.ToDictionary(r => r.City, r => r.Population);

    public int GetPopulation(string city) => _rows[city];
}

public sealed class RecordFinder
{
    private readonly IPopulationSource _source;

    public RecordFinder(IPopulationSource source) => _source = source;

    public int TotalPopulation(IEnumerable<string> cities) => cities.Sum(_source.GetPopulation);
}

// Composition root (Microsoft.Extensions.DependencyInjection):
//   services.AddSingleton<IPopulationSource>(_ => new CsvPopulationSource(LoadRows()));
//   services.AddTransient<RecordFinder>();
// Autofac, as in the book (p. 127):
//   builder.RegisterType<CsvPopulationSource>().As<IPopulationSource>().SingleInstance();
```

Without a container, the composition root holds the one instance and hands it out (Summary, p. 130; the shape is the skill's). C# 10:

```csharp
// continues
public sealed class ReportingModule
{
    // Created once, when the host builds the module at startup.
    private readonly IPopulationSource _source =
        new CsvPopulationSource(new[] { ("Paris", 2_100_000), ("Lyon", 520_000) });

    // Called per request: every finder shares the one source.
    public RecordFinder CreateRecordFinder() => new(_source);
}
```

Classic and lazy forms, only when no place you control builds the object graph and one instance is a hard requirement (pp. 115–116):

```csharp
public sealed class ConfigurationSnapshot
{
    private static readonly Lazy<ConfigurationSnapshot> LazyInstance = new(() => new ConfigurationSnapshot());

    private ConfigurationSnapshot()
    {
    }

    public static ConfigurationSnapshot Instance => LazyInstance.Value;
}
```
