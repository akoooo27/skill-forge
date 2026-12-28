using System.Net;

namespace Outbound.Tests;

public class DownloadTests
{
    [Fact]
    public async Task Slow_destinations_hold_shared_capacity_until_cancel_or_deadline()
    {
        var bodies = new List<MemoryStream>();
        var wire = new Wire((_, _) =>
        {
            var body = new MemoryStream([42]);
            bodies.Add(body);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(body) });
        });
        using var lab = new Lab("exports", wire);
        using var caller = new CancellationTokenSource();
        using var slow = new SlowDestination();
        using var slower = new SlowDestination();
        var first = lab.Downloads.TryCopyAsync(1, slow, caller.Token);
        var second = lab.Downloads.TryCopyAsync(2, slower, default);
        await Task.WhenAll(slow.Started.Task, slower.Started.Task).WaitAsync(TimeSpan.FromSeconds(3));
        Assert.False(await lab.Downloads.TryCopyAsync(3, Stream.Null, default));
        Assert.Equal(2, wire.Attempts);

        caller.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => first.WaitAsync(TimeSpan.FromSeconds(3)));
        Assert.False(bodies[0].CanRead);
        Assert.True(await lab.Downloads.TryCopyAsync(4, Stream.Null, default));
        lab.Clock.Advance(TimeSpan.FromSeconds(5));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => second.WaitAsync(TimeSpan.FromSeconds(3)));
        Assert.All(bodies, body => Assert.False(body.CanRead));
        Assert.Equal(3, wire.Attempts);
    }

    [Fact]
    public async Task Reject_oversize_body_without_restarting_partial_output()
    {
        var wire = new Wire((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StreamContent(new MemoryStream(new byte[1024 * 1024 + 1]))
        }));
        using var lab = new Lab("exports", wire);
        using var staging = new MemoryStream();
        await Assert.ThrowsAsync<InvalidDataException>(() => lab.Downloads.TryCopyAsync(5, staging, default));
        Assert.Equal(1024 * 1024, staging.Length);
        Assert.Equal(1, wire.Attempts);
    }

    private sealed class SlowDestination : MemoryStream
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken token = default)
        {
            Started.TrySetResult();
            await Task.Delay(Timeout.Infinite, token);
        }
    }
}
