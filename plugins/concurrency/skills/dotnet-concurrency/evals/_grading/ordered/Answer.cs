public static class Export
{
    public static async Task RunAsync(IAsyncEnumerable<int> input,
        Func<int, CancellationToken, Task<int>> enrich,
        Func<int, CancellationToken, Task> write, CancellationToken stop)
    {
        using var peers = CancellationTokenSource.CreateLinkedTokenSource(stop);
        var token = peers.Token;
        var batch = new List<int>(8);
        var faults = new System.Collections.Concurrent.ConcurrentQueue<Exception>();

        void Fail(Exception error)
        {
            if (error is not OperationCanceledException || !token.IsCancellationRequested)
                faults.Enqueue(error);
            try { peers.Cancel(); }
            catch (AggregateException callbacks) { faults.Enqueue(callbacks); }
        }

        async Task<int> Transform(int id)
        {
            token.ThrowIfCancellationRequested();
            try { return await enrich(id, token); }
            catch (Exception error)
            {
                Fail(error);
                throw;
            }
        }

        async Task Flush()
        {
            // All started tasks settle, including siblings stopped by Transform.
            int[] rows = await Task.WhenAll(batch.Select(Transform));
            foreach (int row in rows)
            {
                token.ThrowIfCancellationRequested();
                await write(row, token);
            }
            batch.Clear();
        }

        try
        {
            token.ThrowIfCancellationRequested();
            await using var source = input.GetAsyncEnumerator(token);
            try
            {
                while (await source.MoveNextAsync())
                {
                    batch.Add(source.Current);
                    if (batch.Count == 8) await Flush();
                }
                if (batch.Count > 0) await Flush();
            }
            catch (Exception error) { Fail(error); } // Signal before disposal.
        }
        catch (Exception error) { Fail(error); }
        if (!faults.IsEmpty) throw new AggregateException(faults.Distinct<Exception>(ReferenceEqualityComparer.Instance));
        stop.ThrowIfCancellationRequested();
    }
}
