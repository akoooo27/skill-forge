namespace Diagram.Shapes;

public sealed record Group(IReadOnlyList<Shape> Children) : Shape;
