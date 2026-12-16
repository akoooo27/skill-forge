# Observer (ch22, pp. 353–382)

**Intent in the book.** Observer "quite simply, lets one component notify other components that something happened" (p. 353). C# builds it into the language with the `event` keyword, so the chapter is mostly about practical uses: change notification, dependent properties and reactive streams (pp. 353, 382).

## Use it when

- One component must tell others that something happened, without knowing who they are (p. 353).
- Domain changes must update a UI and UI edits must update the data (data binding, pp. 353, 361–366).
- Collections shown in a UI must notify: `BindingList<T>` / `ObservableCollection<T>` (p. 377).
- You want to compose event streams with Rx operators: `IObservable<T>` (pp. 357–361).

## Do not use it, or use something lighter, when

- A plain C# `event` does the job: it is the built-in Observer (pp. 353, 382). Implementing `IObservable<T>` by hand is much more complex and pays off mainly when you feed Rx operators (pp. 358–361).
- You were going to wrap every property in a `Property<T>` proxy for notification: "a bit overkill"; a `SetValue` helper in a base class is enough (p. 372).
- Many components talk to each other in both directions: that is Mediator territory (ch19). See `../neighbours.md` §9.
- You need notifications of values that recompute each other in a cycle with floating-point maths: naive `PropertyChanged` wiring can loop forever (p. 376).

## Forms the book shows

| Form | What it is | Book's stance | Pages |
|---|---|---|---|
| C# events | `event EventHandler<TArgs>`, raised with `?.Invoke`, `+=`/`-=` | The baseline | 353–355 |
| Weak event pattern | `WeakEventManager` so subscriptions don't keep subscribers alive | Use when subscriber lifetime matters | 355–357 |
| Event streams | `IObservable<T>`/`IObserver<T>`; `Subscribe` returns an `IDisposable` | Mainly worth it for Rx | 357–361 |
| `INotifyPropertyChanged` | Setter guards on equality, then raises `PropertyChanged` | Stick to it rather than custom mechanisms | 361–363 |
| Dependent properties | Computed properties notify when their inputs change | Manual approach "doesn't scale"; base-class tracking helps | 366–372 |
| Views | A wrapper that adds notification around a domain object | Keeps notification out of the domain (SoC); "a decorator" | 372–376 |
| Observable collections | `ObservableCollection<T>`, `BindingList<T>` | Suspend notifications for bulk changes; lock for threads | 377 |
| Declarative subscriptions | IoC container wires `ISend<T>`/`IHandle<T>` | "monstrous", reflection, magic strings | 378–382 |

## Pitfalls the book names

- Event subscriptions keep subscribers alive: a .NET memory leak (p. 355).
- Thread safety: a list of observers may be modified while it is being iterated for notification (p. 382); a `HashSet` of subscriptions is not thread-safe (p. 360).
- Bidirectional binding avoids infinite recursion only because setters check for equality (p. 364).
- Notification code inside domain objects mixes concerns and makes switching mechanisms tedious and error-prone (pp. 372–373).

## Neighbours

- **Mediator**: the Observer chapter never mentions it. The Mediator chapter uses events as "a more sophisticated implementation of Mediator" (ch19, pp. 326, 333). See `../neighbours.md` §9.
- **Decorator**: the view that adds notifications "is, of course, a decorator" (p. 374).
- **Memento**: the `IDisposable` returned by `Subscribe()` is "the Memento pattern at work!" (p. 357).
- **Null Object**: `EventArgs.Empty` is a singleton null object (footnote, p. 359).

## Minimal implementation

C# event, rewritten from pp. 354–355.

```csharp
public sealed class FallsIllEventArgs : EventArgs
{
    public FallsIllEventArgs(string address) => Address = address;
    public string Address { get; }
}

public sealed class Patient
{
    public event EventHandler<FallsIllEventArgs>? FallsIll;

    public void CatchACold() => FallsIll?.Invoke(this, new FallsIllEventArgs("221B Baker St"));
}
```

Property change notification, rewritten from pp. 361–363 and the setter helper on p. 372.

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

public abstract class Observable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetValue<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false; // the guard also stops two-way bindings from recursing
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }
}

public sealed class Market : Observable
{
    private decimal _volatility;

    public decimal Volatility
    {
        get => _volatility;
        set => SetValue(ref _volatility, value);
    }
}
```
