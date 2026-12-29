using System.Threading.Channels;

public static class Import
{
    public static async Task RunAsync(IAsyncEnumerable<int> input,
        Func<int, CancellationToken, Task> store, CancellationToken stop)
    {
        var queue = Channel.CreateBounded<int>(1);

        async Task Produce()
        {
            await foreach (int id in input.WithCancellation(stop))
                await queue.Writer.WriteAsync(id, stop);
            queue.Writer.Complete();
        }

        async Task Consume()
        {
            await foreach (int id in queue.Reader.ReadAllAsync(stop))
                await store(id, stop);
        }

        await Task.WhenAll(Produce(), Consume());
    }
}
