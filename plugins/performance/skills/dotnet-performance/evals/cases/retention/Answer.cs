public sealed class Worker
{
    private readonly Dictionary<int, ReadOnlyMemory<byte>> highlights = new();
    public void Record(int tenant, byte[] input) => highlights[tenant] = input.AsMemory(0, 64);
}
