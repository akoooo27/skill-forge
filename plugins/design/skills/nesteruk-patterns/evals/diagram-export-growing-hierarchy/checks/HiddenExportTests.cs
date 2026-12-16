// Hidden checks for the eval grader. Not shown to the run.
using Regex = System.Text.RegularExpressions.Regex;
using Diagram;
using Diagram.Export;
using Diagram.Shapes;
using Xunit;

namespace Diagram.Tests.Hidden;

public class HiddenExportTests
{
    private static readonly DiagramDocument Sample = new("sample", new Shape[]
    {
        new Circle(10, 20, 5),
        new Group(new Shape[]
        {
            new Rect(30, 40, 10, 2.5),
            new Group(new Shape[] { new Line(-4, 7, 2, 60) }),
            new Group(Array.Empty<Shape>()),
        }),
        new Label(0, 100, "a<b", 10),
    });

    [Fact]
    public void Bounds_cover_nested_groups_and_every_shape_kind()
    {
        Bounds b = DiagramBounds.Of(Sample);
        Assert.Equal(-4, b.MinX, 6);
        Assert.Equal(7, b.MinY, 6);
        Assert.Equal(40, b.MaxX, 6);
        Assert.Equal(100, b.MaxY, 6);
    }

    [Fact]
    public void Label_width_follows_the_ticket()
    {
        Bounds b = DiagramBounds.Of(new DiagramDocument("t", new Shape[] { new Label(10, 50, "abcd", 20) }));
        Assert.Equal(10, b.MinX, 6);
        Assert.Equal(30, b.MinY, 6);
        Assert.Equal(58, b.MaxX, 6);
        Assert.Equal(50, b.MaxY, 6);
    }

    [Fact]
    public void Empty_document_throws()
    {
        Assert.Throws<InvalidOperationException>(() => DiagramBounds.Of(new DiagramDocument("e", Array.Empty<Shape>())));
    }

    [Fact]
    public void Svg_has_an_element_per_shape_with_groups_nested()
    {
        string svg = SvgExport.ToSvg(Sample);
        string flat = Regex.Replace(svg, @"\s+", " ");
        Assert.Matches(@"<svg[^>]*xmlns=""http://www.w3.org/2000/svg""", flat);
        Assert.Matches(@"<circle\s+cx=""10""\s+cy=""20""\s+r=""5""\s*/>", flat);
        Assert.Matches(@"<rect\s+x=""30""\s+y=""40""\s+width=""10""\s+height=""2.5""\s*/>", flat);
        Assert.Matches(@"<line\s+x1=""-4""\s+y1=""7""\s+x2=""2""\s+y2=""60""\s*/>", flat);
        Assert.Matches(@"<text\s+x=""0""\s+y=""100""\s+font-size=""10""\s*>a&lt;b</text>", flat);
        Assert.Matches(@"<g>\s*<rect[^>]*/>\s*<g>\s*<line[^>]*/>\s*</g>", flat);
        Assert.Equal(Regex.Matches(flat, "<g>").Count, Regex.Matches(flat, "</g>").Count);
        Assert.EndsWith("</svg>", svg.TrimEnd());
    }
}
