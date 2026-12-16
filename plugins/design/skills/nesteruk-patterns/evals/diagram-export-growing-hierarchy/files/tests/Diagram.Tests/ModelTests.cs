using Diagram;
using Diagram.Shapes;

namespace Diagram.Tests;

public class ModelTests
{
    [Fact]
    public void Bounds_union_covers_both_boxes()
    {
        Bounds u = new Bounds(0, 0, 10, 10).Union(new Bounds(5, -5, 20, 8));
        Assert.Equal(new Bounds(0, -5, 20, 10), u);
        Assert.Equal(20, u.Width);
    }

    [Fact]
    public void Shapes_are_values()
    {
        Assert.Equal(new Circle(1, 2, 3), new Circle(1, 2, 3));
    }
}
