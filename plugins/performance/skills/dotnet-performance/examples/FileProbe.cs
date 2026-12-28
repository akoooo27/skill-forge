using System.Buffers;

internal static class FileProbe
{
    private const int BufferSize = 64 * 1024;

    private readonly record struct Scan(long Bytes, long Sum, int BufferCapacity, int? ReadCalls);

    private static async Task<Scan> ReadWholeFileAsync(string path, CancellationToken cancellationToken)
    {
        byte[] data = await File.ReadAllBytesAsync(path, cancellationToken);
        return new Scan(data.Length, Sum(data), data.Length, null);
    }

    private static async Task<Scan> ReadBufferedAsync(
        Stream source, byte[] buffer, int bufferSize, CancellationToken cancellationToken)
    {
        long bytes = 0;
        long sum = 0;
        int reads = 0;
        while (true)
        {
            int count = await source.ReadAsync(buffer.AsMemory(0, bufferSize), cancellationToken);
            reads++;
            if (count == 0)
                return new Scan(bytes, sum, buffer.Length, reads);

            bytes += count;
            sum += Sum(buffer.AsSpan(0, count));
        }
    }

    private static async Task<Scan> ReadPooledAsync(Stream source, ArrayPool<byte> pool, CancellationToken cancellationToken)
    {
        byte[] buffer = pool.Rent(BufferSize);
        try
        {
            return await ReadBufferedAsync(source, buffer, BufferSize, cancellationToken);
        }
        finally
        {
            pool.Return(buffer, clearArray: true);
        }
    }

    private static long Sum(ReadOnlySpan<byte> data)
    {
        long sum = 0;
        foreach (byte value in data)
            sum += value;
        return sum;
    }

    public static async Task VerifyAsync()
    {
        var directory = Directory.CreateTempSubdirectory("dotnet-performance-");
        try
        {
            string path = Path.Combine(directory.FullName, "payload.bin");
            foreach (int bytes in new[] { 0, 2 * BufferSize, 2 * BufferSize + 31, 16 * 1024 * 1024 + 31 })
            {
                long expected = await WriteFixtureAsync(path, bytes);
                Scan whole = await ReadWholeFileAsync(path, default);

                await using var bufferedSource = OpenForRead(path);
                Scan buffered = await ReadBufferedAsync(bufferedSource, new byte[BufferSize], BufferSize, default);
                await using var pooledSource = OpenForRead(path);
                Scan pooled = await ReadPooledAsync(pooledSource, ArrayPool<byte>.Shared, default);

                foreach (Scan actual in new[] { whole, buffered, pooled })
                    Check.Equal(((long)bytes, expected), (actual.Bytes, actual.Sum));

                Console.WriteLine($"File {bytes} bytes, sum {expected}, buffer capacities whole/buffered/pooled " +
                    $"{whole.BufferCapacity}/{buffered.BufferCapacity}/{pooled.BufferCapacity}, " +
                    $"stream reads buffered/pooled {buffered.ReadCalls}/{pooled.ReadCalls}.");
            }

            var canceled = new CancellationToken(canceled: true);
            await using var source = OpenForRead(path);
            await Check.ThrowsAsync<OperationCanceledException>(async () => await ReadWholeFileAsync(path, canceled));
            await Check.ThrowsAsync<OperationCanceledException>(async () =>
                await ReadBufferedAsync(source, new byte[BufferSize], BufferSize, canceled));
            await Check.ThrowsAsync<OperationCanceledException>(async () =>
                await ReadPooledAsync(source, ArrayPool<byte>.Shared, canceled));
        }
        finally
        {
            directory.Delete(recursive: true);
        }

        await VerifyLeaseAsync();
    }

    private static async Task VerifyLeaseAsync()
    {
        var pool = new CheckingPool();
        await using var shortReads = new ShortReadStream([1, 2, 3, 4, 5]);
        var scanned = await ReadPooledAsync(shortReads, pool, default);
        Check.Equal((5L, 15L, 3), (scanned.Bytes, scanned.Sum, scanned.ReadCalls!.Value));
        Check.Equal((false, 1), (pool.HasLease, pool.Returns));

        await using var broken = new FailingStream();
        await Check.ThrowsAsync<IOException>(async () => await ReadPooledAsync(broken, pool, default));
        Check.Equal((false, 2), (pool.HasLease, pool.Returns));

        using var cancellation = new CancellationTokenSource();
        await using var pending = new PendingStream();
        Task<Scan> operation = ReadPooledAsync(pending, pool, cancellation.Token);
        await pending.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Check.Equal((true, 2), (pool.HasLease, pool.Returns));
        cancellation.Cancel();
        await Check.ThrowsAsync<OperationCanceledException>(() => operation);
        Check.Equal((false, 3), (pool.HasLease, pool.Returns));
    }

    private static FileStream OpenForRead(string path) => new(path, new FileStreamOptions
    {
        Access = FileAccess.Read,
        Mode = FileMode.Open,
        Share = FileShare.Read,
        Options = FileOptions.Asynchronous | FileOptions.SequentialScan
    });

    private static async Task<long> WriteFixtureAsync(string path, int length)
    {
        byte[] block = Enumerable.Range(0, BufferSize).Select(i => (byte)(i % 251)).ToArray();
        await using var file = File.Create(path);
        int remaining = length;
        while (remaining > 0)
        {
            int count = Math.Min(remaining, block.Length);
            await file.WriteAsync(block.AsMemory(0, count));
            remaining -= count;
        }

        // The deterministic pattern supplies the reference without reading the file back.
        long fullBlockSum = PatternSum(block.Length);
        return length / block.Length * fullBlockSum + PatternSum(length % block.Length);
    }

    private static long PatternSum(int count)
    {
        int remainder = count % 251;
        return count / 251 * 31_375L + remainder * (remainder - 1L) / 2;
    }

    private sealed class ShortReadStream(byte[] data) : MemoryStream(data, writable: false)
    {
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            base.ReadAsync(buffer[..Math.Min(3, buffer.Length)], cancellationToken);
    }

    private sealed class FailingStream : MemoryStream
    {
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            ValueTask.FromException<int>(new IOException("Read failed."));
    }

    private sealed class PendingStream : MemoryStream
    {
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            Entered.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return 0;
        }
    }

    private sealed class CheckingPool : ArrayPool<byte>
    {
        private readonly byte[] buffer = new byte[BufferSize + 11];

        public bool HasLease { get; private set; }
        public int Returns { get; private set; }

        public override byte[] Rent(int minimumLength)
        {
            Check.Equal(BufferSize, minimumLength);
            Check.Equal(false, HasLease);
            HasLease = true;
            Array.Fill(buffer, byte.MaxValue);
            return buffer;
        }

        public override void Return(byte[] array, bool clearArray = false)
        {
            Check.Equal(true, ReferenceEquals(buffer, array));
            Check.Equal(true, HasLease);
            Check.Equal(true, clearArray);
            Array.Clear(array);
            HasLease = false;
            Returns++;
        }
    }
}
