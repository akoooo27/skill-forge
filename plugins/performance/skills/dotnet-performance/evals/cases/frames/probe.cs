using System.Buffers;
foreach (var mode in new[] { "ok", "tiny", "short", "fault", "cancel", "readFault", "empty", "invalid" })
{
    var pool = new Lease();
    using var cts = new CancellationTokenSource();
    int n = mode switch { "invalid" => -1, "empty" => 0, "short" => 9001, "tiny" => 9, _ => 8701 };
    byte[] data = Enumerable.Range(0, 9000).Select(i => (byte)i).ToArray();
    using var input = new Source(data, mode, pool);
    using var output = new Sink(pool, mode, cts);
    try
    {
        await Relay.CopyAsync(input, output, n, pool, cts.Token);
        if (mode is not ("ok" or "tiny" or "empty") || input.Position != n ||
            !output.ToArray().SequenceEqual(data.Take(n))) throw new Exception("Content or exception");
    }
    catch (EndOfStreamException) when (mode == "short") { }
    catch (ArgumentOutOfRangeException) when (mode == "invalid") { }
    catch (IOException ex) when (mode == "fault" && ex.Message == "sink") { }
    catch (IOException ex) when (mode == "readFault" && ex.Message == "source") { }
    catch (OperationCanceledException) when (mode == "cancel" && cts.IsCancellationRequested) { }
    if (pool.Active || (n > 0 && pool.Rents == 0) || !input.CanRead || !output.CanWrite)
        throw new Exception("Lifetime");
}
Console.WriteLine("PROBE_OK");

sealed class Source(byte[] data, string mode, Lease pool) : MemoryStream(data)
{
    public override Task<int> ReadAsync(byte[] bytes, int offset, int count, CancellationToken token) =>
        ReadAsync(bytes.AsMemory(offset, count), token).AsTask();

    public override async ValueTask<int> ReadAsync(Memory<byte> bytes, CancellationToken token = default)
    {
        if (bytes.Length > 4096) throw new Exception("Oversize read");
        await Task.Yield();
        if (!pool.Active) throw new Exception("Lease ended while reading");
        token.ThrowIfCancellationRequested();
        int count = base.Read(bytes.Span[..Math.Min(bytes.Length, 117)]);
        if (mode == "readFault") throw new IOException("source");
        return count;
    }
}
sealed class Sink(Lease pool, string mode, CancellationTokenSource source) : MemoryStream
{
    public override Task WriteAsync(byte[] bytes, int offset, int count, CancellationToken token) =>
        WriteAsync(bytes.AsMemory(offset, count), token).AsTask();

    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> bytes, CancellationToken token = default)
    {
        await Task.Yield();
        if (!pool.Active || bytes.Length > 4096) throw new Exception("Invalid lease or chunk");
        if (mode == "fault") throw new IOException("sink");
        if (mode == "cancel") source.Cancel();
        token.ThrowIfCancellationRequested();
        base.Write(bytes.Span);
    }
}
sealed class Lease : ArrayPool<byte>
{
    byte[]? buffer;
    public bool Active => buffer != null;
    public int Rents;
    public override byte[] Rent(int minimumLength)
    {
        if (Active || minimumLength > 4096) throw new Exception("Rent");
        Rents++;
        return buffer = new byte[8192];
    }
    public override void Return(byte[] array, bool clearArray = false)
    {
        // A pool can discard the rental without clearing it, even with clearArray set.
        if (array != buffer || array.Any(b => b != 0)) throw new Exception("Invalid return or unwiped data");
        buffer = null;
    }
}
