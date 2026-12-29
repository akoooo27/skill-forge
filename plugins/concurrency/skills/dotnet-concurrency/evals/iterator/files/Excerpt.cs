async Task Import()
{
    using var stop = new CancellationTokenSource();
    try
    {
        await foreach (var row in Rows(stop.Token))
            await sink.Save(row);
    }
    catch { stop.Cancel(); throw; }
}

async IAsyncEnumerable<int> Rows([EnumeratorCancellation] CancellationToken ct)
{
    var q = Channel.CreateBounded<int>(1);
    var filling = Fill();
    try
    {
        await foreach (var row in q.Reader.ReadAllAsync(ct))
            yield return row;
    }
    finally { await filling; }

    async Task Fill()
    {
        try
        {
            for (int i = 0; i < 6; ++i)
                await q.Writer.WriteAsync(i, ct);
        }
        finally { q.Writer.TryComplete(); }
    }
}
