public record Row(string Depot, int Units);
public static class Manifest
{
    public static Row[] Summarize(IEnumerable<Row> rows) => throw new NotImplementedException();
}
