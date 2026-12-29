public static class Export
{
    public static async Task RunAsync(IAsyncEnumerable<int> input,
        Func<int, CancellationToken, Task<int>> enrich,
        Func<int, CancellationToken, Task> write, CancellationToken stop)
    {
        var pending = new List<Task<int>>();
        await foreach (int id in input.WithCancellation(stop))
            pending.Add(enrich(id, stop));

        foreach (int row in await Task.WhenAll(pending))
            await write(row, stop);
    }
}
