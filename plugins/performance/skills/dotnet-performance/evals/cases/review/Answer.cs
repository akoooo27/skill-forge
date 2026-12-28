public sealed record Item(int Rank);
public static class Picker
{
    public static Item? Best(Item[] items) => items.OrderBy(x => x.Rank).FirstOrDefault();
}
