using System.Threading.Channels;

public static class Import
{
    public static async Task RunAsync(IAsyncEnumerable<int> input,
        Func<int, CancellationToken, Task> store, CancellationToken stop)
    {
        using var peers = CancellationTokenSource.CreateLinkedTokenSource(stop);
        var token = peers.Token;
        var queue = Channel.CreateBounded<int>(1);
        var faults = new System.Collections.Concurrent.ConcurrentQueue<Exception>();

        void Fail(Exception error)
        {
            if (error is not OperationCanceledException || !token.IsCancellationRequested)
                faults.Enqueue(error);
            try { peers.Cancel(); }
            catch (AggregateException callbacks) { faults.Enqueue(callbacks); }
        }

        async Task Produce()
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await using var source = input.GetAsyncEnumerator(token);
                try
                {
                    while (await source.MoveNextAsync())
                        await queue.Writer.WriteAsync(source.Current, token);
                }
                catch (Exception error) { Fail(error); }
            }
            catch (Exception error) { Fail(error); }
            finally { queue.Writer.TryComplete(); }
        }

        async Task Consume()
        {
            try
            {
                await foreach (int id in queue.Reader.ReadAllAsync(token))
                {
                    token.ThrowIfCancellationRequested();
                    await store(id, token);
                }
            }
            catch (Exception error) { Fail(error); }
        }

        await Task.WhenAll(Produce(), Consume());
        if (!faults.IsEmpty) throw new AggregateException(faults);
        stop.ThrowIfCancellationRequested();
    }
}
