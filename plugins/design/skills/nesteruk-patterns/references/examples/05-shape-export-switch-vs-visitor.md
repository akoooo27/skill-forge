# Example 5: type switch first, Visitor later (shape export)

**Request.** "We have `Circle`, `Rect` and `Polygon` records. We need SVG export now and JSON export next sprint. Someone suggested the Visitor pattern."

**Gate.** Present force: two operations over a small hierarchy, one needed now and one planned with a date. **Passes** for "separate operations from the data" (SRP, ch26 Intrusive Visitor, p. 419), but not yet for double dispatch.

**Neighbours (neighbours.md §8).** The book says a type switch is a viable place to stop (ch26 Reflective Visitor, p. 422) and limits the classic visitor to stable hierarchies (p. 441). For simple data, "there's little point in constructing an OOP-heavy solution" (ch26 Visitor Adapter, p. 448).

**Decision.** One exporter class per format, each with a switch expression over the shape types. Move to a classic visitor only if (a) the hierarchy has stabilized, (b) operations keep multiplying, and (c) a forgotten case must be a compile error rather than a default branch. The book notes the switch's weakness: a new type is silently unhandled unless you throw (p. 421).

```csharp
using System.Globalization;

public abstract record Shape;
public sealed record Circle(double X, double Y, double R) : Shape;
public sealed record Rect(double X, double Y, double W, double H) : Shape;

public static class SvgExporter
{
    public static string Export(Shape shape) => shape switch
    {
        Circle c => string.Create(CultureInfo.InvariantCulture, $"<circle cx=\"{c.X}\" cy=\"{c.Y}\" r=\"{c.R}\"/>"),
        Rect r => string.Create(CultureInfo.InvariantCulture, $"<rect x=\"{r.X}\" y=\"{r.Y}\" width=\"{r.W}\" height=\"{r.H}\"/>"),
        _ => throw new NotSupportedException($"No SVG export for {shape.GetType().Name}"),
    };
}
```

**Report excerpt.** "Visitor (ch26) in its lightest form: a switch expression per exporter (pp. 419–422). Classic double dispatch is deferred until the hierarchy is stable (p. 441). Unknown shapes throw, which is one of the two handling options the book lists (p. 421)."
