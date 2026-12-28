using System.Buffers;
public static class Relay
{
    public static Task CopyAsync(Stream input, Stream output, int length, ArrayPool<byte> pool, CancellationToken token)
        => throw new NotImplementedException();
}
