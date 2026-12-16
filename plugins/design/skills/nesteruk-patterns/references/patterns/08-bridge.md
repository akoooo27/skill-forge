# Bridge (ch8, pp. 159–166)

**Intent in the book.** Avoid "state space explosion": when a system has two or more dimensions that can each grow, encoding every combination as a class multiplies types in a Cartesian-product fashion (`RedSquare`, `BlueCircle`, `RasterSquare`, `VectorCircle`) (p. 159; Summary, p. 166). Bridge connects the aspects of an object "using, ahem, references" (p. 159). It is "nothing more than the application of the Dependency Inversion Principle" (Dynamic Prototyping Bridge, p. 163).

## Use it when

- Class names combine two independent aspects and both lists will grow (p. 159).
- The second aspect has its own state or behavior, so an enum would push `if`/`switch` logic into unrelated classes (p. 159).
- You want adding a shape or a renderer to cost M or M+N changes, not M×N (Conventional Bridge, pp. 160–161).

## Do not use it, or use something lighter, when

- The aspect is merely a trait: use an enum. "The best approach to Bridge is still active avoidance (e.g., replace classes with enums, if possible)" (p. 159; Summary, p. 166).
- Only one dimension varies: that is plain polymorphism or a Strategy, not a Bridge (this skill's reading; **the book does not compare Bridge with Strategy**).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Conventional bridge | Abstract `Shape` holds an `IRenderer`; each shape's `Draw()` calls its `RenderXxx` | Two growing hierarchies | The core form | 159–163 |
| Overloads instead of `RenderXxx` | `Render(Circle)`, `Render(Square)` | Shapes are not parents/children of each other | "The choice is up to you" | 160 |
| Container-supplied implementor | The container injects the default renderer into every shape | App-wide default implementation | Shown with Autofac | 162–163 |
| Dynamic prototyping bridge | Replace an implementation compiled at runtime through its interface | Runtime code replacement | Conceptual; both sides must be interfaces | 163–166 |

## Pitfalls the book names

- Each new shape still adds one member to every renderer, and each new renderer implements one member per shape; the gain is avoiding M×N classes (p. 161).
- A shape with extra constructor arguments needs positional parameters, defaults or a delegate factory when resolved from a container (p. 163).

## Neighbours

- **Adapter, Strategy**: the chapter mentions neither. See `../neighbours.md` §2 for this skill's distinctions, marked as such.
- **DIP**: the bridge is DIP applied across two hierarchies (p. 163; `../principles.md` §6).

## Minimal implementation

Rewritten from Conventional Bridge (pp. 160–162). C# 10.

```csharp
public interface IRenderer
{
    string RenderCircle(float radius);
    string RenderSquare(float side);
}

public sealed class VectorRenderer : IRenderer
{
    public string RenderCircle(float radius) => $"vector circle r={radius}";
    public string RenderSquare(float side) => $"vector square a={side}";
}

public sealed class RasterRenderer : IRenderer
{
    public string RenderCircle(float radius) => $"pixels for circle r={radius}";
    public string RenderSquare(float side) => $"pixels for square a={side}";
}

public abstract class Shape
{
    protected readonly IRenderer Renderer; // the bridge

    protected Shape(IRenderer renderer) => Renderer = renderer;

    public abstract string Draw();
}

public sealed class Circle : Shape
{
    private readonly float _radius;

    public Circle(IRenderer renderer, float radius) : base(renderer) => _radius = radius;

    public override string Draw() => Renderer.RenderCircle(_radius);
}

public sealed class Square : Shape
{
    private readonly float _side;

    public Square(IRenderer renderer, float side) : base(renderer) => _side = side;

    public override string Draw() => Renderer.RenderSquare(_side);
}
// 2 shapes + 2 renderers = 4 classes, not RasterCircle, VectorCircle, RasterSquare, VectorSquare.
```
