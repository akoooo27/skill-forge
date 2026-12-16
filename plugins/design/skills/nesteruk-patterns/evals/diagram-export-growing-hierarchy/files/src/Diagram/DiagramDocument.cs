using Diagram.Shapes;

namespace Diagram;

public sealed record DiagramDocument(string Title, IReadOnlyList<Shape> Shapes);
