public sealed class Coordinator(Func<int, Task> quote)
{
    private readonly object gate = new();
    private readonly HashSet<int> taken = new();
    private int remaining = 1;

    public async Task<bool> Reserve(int seat)
    {
        lock (gate)
            if (remaining == 0 || taken.Contains(seat)) return false;
        await quote(seat);
        lock (gate)
        {
            taken.Add(seat);
            remaining--;
            return true;
        }
    }
}
