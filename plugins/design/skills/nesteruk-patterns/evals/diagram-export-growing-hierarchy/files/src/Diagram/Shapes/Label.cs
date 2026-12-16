namespace Diagram.Shapes;

/// <summary>Text whose baseline starts at (X, Y).</summary>
public sealed record Label(double X, double Y, string Text, double FontSize) : Shape;
