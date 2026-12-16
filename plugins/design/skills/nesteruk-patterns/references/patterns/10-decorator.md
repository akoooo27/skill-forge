# Decorator (ch10, pp. 179–202)

**Intent in the book.** Add behaviour to an existing object without modifying its type (OCP) and without an explosion of derived types, even when the type is sealed or already uses its single base class (p. 179). Its "crucial aspect is composability": several decorators can be applied to one object, in any order (Summary, p. 202).

## Use it when

- You need several independent enhancements that can be combined: two enhancements give 3 combinations of subclasses, three give 7 (p. 179).
- The class to extend is sealed, or it already inherits from something you cannot change (p. 179).
- You want to add a cross-cutting behaviour (logging, retry, caching, auditing) around calls on an interface you own, keeping the wrapped class untouched (OCP, pp. 6–12 and p. 179).
- You want to expose an existing object through an extra interface or extra members (Adapter-Decorator, p. 185; multiple inheritance via interfaces, pp. 186–189).

## Do not use it, or use something lighter, when

- You need to **keep the API exactly as it is** and only control access, laziness, location or logging. That is Proxy's goal, not Decorator's (ch13, pp. 227, 248). See `../neighbours.md` §5.
- A single, fixed enhancement is enough and nothing else will be stacked on top. The book does not state this rule; treat it as the skill's judgment, based on composability being the pattern's "crucial aspect" (p. 202).
- You were planning static (generic) decorators: in C# their uses are "very, very limited" (p. 201).
- You need decorator-cycle policies: the book's attempt is "completely ad hoc" (p. 199). Avoid building this unless the requirement is explicit.

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Delegating wrapper | Class holds the original, re-exposes its members (IDE "generate delegating members"), adds new ones | Extending a sealed class like `StringBuilder` | The basic mechanism | 180–181 |
| Adapter-Decorator | Wrapper that also changes or adds operators/members to fit another API | You need both a new interface and extra behaviour | Legitimate combination | 185 |
| Multiple inheritance with interfaces | Class implements several interfaces and aggregates one object per interface, forwarding to each | Combining behaviours of several classes | Works; collisions (two `Age` properties) need manual resolution | 186–189 |
| Default interface members | Interfaces carry default behaviour; the class implements them | Same, with less forwarding code | Only "partially" mitigates collisions | 189–190 |
| Dynamic decorator composition | Decorators implement the same interface as the decorated object and take it in the constructor | Several runtime-composable enhancements | The main form; you "lose all type information" through the layers | 191–193 |
| Static decorator composition | Decorators as generic types `ColoredShape<T> where T : Shape, new()` | Never in practice | "very, very limited" in C# | 199–201 |
| Functional decorator | A function wrapping another function (the book's example, in F#, times a function's execution) | Decorating a single operation, not an object | "a natural consequence of functional composition" | 201–202 |

## Pitfalls the book names

- Each decorator layer hides the members of what it wraps: a decorated `Circle` can no longer be resized (p. 193).
- Nothing stops a client from applying the same decorator twice. Detecting this needs policies, and the book's solution is ad hoc (pp. 194–199).
- Delegating members must be kept in sync with the wrapped type by hand or by tooling (pp. 180–181).
- A functional decorator cannot see the name of the wrapped function, so you pass it separately, "not an ideal solution" (p. 202).

## Neighbours

- **Proxy**: same mechanics (wrap and forward). Proxy preserves the original API exactly or as closely as possible (ch13, p. 227); unlike Decorator it does not add new members unless it cannot be helped (p. 248). See `../neighbours.md` §5.
- **Adapter**: an adapter changes the interface you have into the one you need (ch7, p. 157). A decorator can act as an adapter at the same time (p. 185).
- **Composite**: the book never compares them. See `../neighbours.md` §6.
- **Strategy**: the book uses Strategy only to plug cycle policies into decorators (pp. 194–199).
- **ISP**: the multifunction printer in ch1 aggregates a printer and a scanner and forwards to them, and the book calls that a decorator (p. 18).
- **Observer**: a view object wrapping a model and adding change notifications is a decorator (ch22, pp. 373–374).

## Minimal implementation

Dynamic decorator composition, rewritten from pp. 191–193. Every decorator implements the same interface and takes the object it decorates. C# 10.

```csharp
public interface IShape
{
    string AsString();
}

public sealed class Circle : IShape
{
    private readonly float _radius;

    public Circle(float radius) => _radius = radius;

    public void Resize(float factor) { /* lost once the circle is decorated */ }

    public string AsString() => $"A circle of radius {_radius}";
}

public sealed class ColoredShape : IShape
{
    private readonly IShape _shape;
    private readonly string _color;

    public ColoredShape(IShape shape, string color)
    {
        _shape = shape;
        _color = color;
    }

    public string AsString() => $"{_shape.AsString()} has the color {_color}";
}

public sealed class TransparentShape : IShape
{
    private readonly IShape _shape;
    private readonly float _transparency;

    public TransparentShape(IShape shape, float transparency)
    {
        _shape = shape;
        _transparency = transparency;
    }

    public string AsString() => $"{_shape.AsString()} has {_transparency * 100.0f}% transparency";
}

public static class DecoratorUsage
{
    public static string Demo()
    {
        IShape shape = new TransparentShape(new ColoredShape(new Circle(2), "red"), 0.5f);
        return shape.AsString(); // decorators compose in any order
    }
}
```

The same idea applied to a service interface, which is how the skill applies the book's mechanism to cross-cutting concerns (the example domain is the skill's own; the structure is the dynamic decorator from pp. 191–193):

```csharp
public interface IQuoteSource
{
    Task<decimal> GetQuoteAsync(string symbol);
}

public sealed class LoggingQuoteSource : IQuoteSource
{
    private readonly IQuoteSource _inner;
    private readonly Action<string> _log;

    public LoggingQuoteSource(IQuoteSource inner, Action<string> log)
    {
        _inner = inner;
        _log = log;
    }

    public async Task<decimal> GetQuoteAsync(string symbol)
    {
        _log($"quote requested: {symbol}");
        decimal quote = await _inner.GetQuoteAsync(symbol);
        _log($"quote received: {symbol} = {quote}");
        return quote;
    }
}
```

Functional decorator, translated to C# from the F# example on pp. 201–202 (the book times the call; this version logs entry and exit): wrap a function, not an object.

```csharp
public static class Logged
{
    public static Func<T, TResult> Wrap<T, TResult>(Func<T, TResult> func, string name, Action<string> log)
    {
        return arg =>
        {
            log($"Entering {name}");
            TResult result = func(arg);
            log($"Exiting {name}");
            return result;
        };
    }
}
```
