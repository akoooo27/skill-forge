# Adapter (ch7, pp. 133–157)

**Intent in the book.** "We are given an interface, but we want a different one", and an adapter built over the given interface gets us there (p. 133). It "adapts the interface you have to the interface you need" (Summary, p. 157). The motivating case: a library that only draws pixels, and a domain of lines and rectangles (pp. 133–135).

## Use it when

- A dependency works in a different representation or API than the one your code needs (pixels vs vector geometry) (pp. 133–135).
- An implicit API (a serializer) cannot handle one of your member types, so you expose a projection it can handle: a property adapter, or surrogate (Property Adapter (Surrogate), pp. 142–144).
- Values must cross in both directions (a text box bound to an `int`): a bidirectional adapter, like WPF's `IValueConverter` (Bidirectional Adapter, pp. 155–156).

## Do not use it, or use something lighter, when

- .NET already ships the adapter: ADO.NET providers, `DbDataAdapter`, LINQ providers and expression trees, `TextReader`/`StreamWriter`/`StringWriter`, `IValueConverter`, P/Invoke signatures and COM wrappers (Adapters in the .NET Framework, pp. 156–157).
- A surrogate property exists only to please `XmlSerializer`: "You really want to use third-party serialization components if you can"; with a JSON serializer the problem disappears (p. 144 footnote).
- The projection does not have to sit on the data class: a separate class such as a ViewModel is the usual place (p. 142).
- Several subsystems need simplifying rather than one interface converting: that is a Façade (see `../neighbours.md` §3; the book does not compare the two).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Adapter producing temporaries | Takes the adaptee, exposes it through the target interface (`IEnumerable<Point>`) | Representation conversion | Core form | 135–136 |
| Caching adapter | Cache the converted data, keyed by the adaptee itself | Conversion repeats on every call | Recommended; key on the object, not its hash; mind strong references | 136–142 |
| Lazy adapter | Convert only when enumerated | Conversion may not be needed | "additional optimization" | 142, 157 |
| Property adapter (surrogate) | Extra property projecting a member into a type an implicit API accepts | Serializer limitations you cannot avoid | Common but SOLID-ambiguous; prefer a better serializer | 142–144 |
| Generic value adapter | Types wrapping literals so they can be generic arguments | Dimensions as generic parameters | "both trivial and, unfortunately, ugly" | 144–152 |
| Adapter in DI | Container builds one component per registered component (Autofac `RegisterAdapter`) | One-to-one derived components | "not an adapter in the classic sense" | 152–155 |
| Bidirectional adapter | `Convert` and `ConvertBack` | Two-way binding | He would prefer a strongly typed `IValueConverter<TFrom, TTo>` | 155–156 |

## Pitfalls the book names

- Adaptation can generate temporary data; regenerating it on every call wastes work (pp. 136, 157).
- Hash-keyed caches can collide and silently return wrong data; IDE-generated hash codes "might not be as robust as you think" (pp. 140–141).
- Keying a cache on the adaptee holds strong references and ties lifetimes (p. 142).
- Surrogate properties need exact types (array, not `List`; `ValueTuple`, not `Tuple`) and are found only by trial and error (pp. 143–144).

## Neighbours

- **Decorator**: "You can also have a decorator that acts as an adapter" (Adapter-Decorator, ch10, p. 185).
- **Proxy** preserves the original API exactly or as closely as possible; Adapter changes it (ch13, p. 227).
- **Façade**: no comparison in the book; see `../neighbours.md` §3.
- **Iterator adapter** (ch18, pp. 315–316) and **visitor adapter** (ch26, pp. 447–450) are adapters applied to those patterns.

## Minimal implementation

Rewritten from the book's lazy, adaptee-keyed adapter (pp. 135–142): a line adapted to the points a pixel API needs. C# 10.

```csharp
using System.Collections;

public readonly record struct Point(int X, int Y);

public readonly record struct Line(Point Start, Point End);

// Target API: the only thing the library can draw.
public static class PixelCanvas
{
    public static int Drawn { get; private set; }

    public static void DrawPoint(Point p) => Drawn++;
}

public sealed class LineToPointAdapter : IEnumerable<Point>
{
    // Keyed by the adaptee itself, so hash collisions cannot corrupt the cache (pp. 141–142).
    private static readonly Dictionary<Line, List<Point>> Cache = new();
    private readonly Line _line;

    public LineToPointAdapter(Line line) => _line = line;

    public IEnumerator<Point> GetEnumerator() => Prepare().GetEnumerator(); // lazy (p. 142)

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private List<Point> Prepare()
    {
        if (Cache.TryGetValue(_line, out List<Point>? points))
        {
            return points;
        }

        points = new List<Point>();
        int left = Math.Min(_line.Start.X, _line.End.X), right = Math.Max(_line.Start.X, _line.End.X);
        int top = Math.Min(_line.Start.Y, _line.End.Y), bottom = Math.Max(_line.Start.Y, _line.End.Y);
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                points.Add(new Point(x, y)); // horizontal and vertical lines only, as in the book
            }
        }

        Cache[_line] = points;
        return points;
    }
}

public static class AdapterUsage
{
    public static void Draw(IEnumerable<Line> lines)
    {
        foreach (Line line in lines)
        {
            foreach (Point p in new LineToPointAdapter(line))
            {
                PixelCanvas.DrawPoint(p);
            }
        }
    }
}
```

Object adapter that implements an interface your code owns and forwards to a differently shaped dependency. The book's examples adapt to collection and converter interfaces rather than to a client-defined service interface, so this shape follows the classic structure ([Adapter.Conceptual](https://github.com/RefactoringGuru/design-patterns-csharp/tree/main/Adapter.Conceptual), written independently; listed in `../beyond-the-book.md`). C# 10.

```csharp
// The interface our code depends on.
public interface ITemperatureSensor
{
    double ReadCelsius();
}

// Third-party type we cannot change.
public sealed class LegacyThermometer
{
    public int ReadTenthsOfFahrenheit() => 986;
}

public sealed class LegacyThermometerAdapter : ITemperatureSensor
{
    private readonly LegacyThermometer _adaptee;

    public LegacyThermometerAdapter(LegacyThermometer adaptee) => _adaptee = adaptee;

    public double ReadCelsius() => (_adaptee.ReadTenthsOfFahrenheit() / 10.0 - 32) * 5 / 9;
}
```
