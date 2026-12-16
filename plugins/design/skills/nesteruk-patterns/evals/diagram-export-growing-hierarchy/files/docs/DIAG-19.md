# DIAG-19: SVG export and bounding boxes

Two features for the export service. Put the code in `src/Diagram/Export/`.

## 1. `string SvgExport.ToSvg(DiagramDocument document)`

Returns one SVG document:

- Root: `<svg xmlns="http://www.w3.org/2000/svg">` … `</svg>`
- `Circle` → `<circle cx=".." cy=".." r=".." />`
- `Rect` → `<rect x=".." y=".." width=".." height=".." />`
- `Line` → `<line x1=".." y1=".." x2=".." y2=".." />`
- `Label` → `<text x=".." y=".." font-size="..">text</text>`, with `&`, `<` and `>` escaped
- `Group` → `<g>` … children … `</g>`
- Numbers in invariant culture, shortest form (`10`, `2.5`).

## 2. `Bounds DiagramBounds.Of(DiagramDocument document)`

The smallest box that contains every shape, including shapes inside groups.

- `Circle`: (X − Radius, Y − Radius) to (X + Radius, Y + Radius)
- `Rect`: (X, Y) to (X + Width, Y + Height)
- `Line`: the min and max of its two points
- `Label`: (X, Y − FontSize) to (X + 0.6 × FontSize × Text.Length, Y)
- An empty group contributes nothing. A document with nothing to measure throws `InvalidOperationException`.

PNG and PDF export are planned for next quarter.

> Tech lead: "Sounds like a job for the Visitor pattern."
