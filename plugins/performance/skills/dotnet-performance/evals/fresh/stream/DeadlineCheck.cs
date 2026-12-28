using System.Diagnostics;
using System.Net;

// Run the reviewed patch against cooperative, in-memory endpoints. No real HTTP calls.
var checks = from stall in Enum.GetValues<Stall>()
             from cancelByCaller in new[] { false, true }
             where stall != Stall.None || !cancelByCaller
             select Exercise(stall, cancelByCaller);
await Task.WhenAll(checks).WaitAsync(TimeSpan.FromSeconds(40));

static async Task Exercise(Stall stall, bool cancelByCaller)
{
    var handler = new Handler(stall);
    using var client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
    using var sink = new Sink(handler);
    using var caller = new CancellationTokenSource();
    var watch = Stopwatch.StartNew();
    double expectedSeconds = 30;
    var transfer = new Proxy(client).Forward(new Uri("https://example.invalid/"), sink, caller.Token);
    if (cancelByCaller)
    {
        await handler.Stalled.Task;
        expectedSeconds = watch.Elapsed.TotalSeconds;
        caller.Cancel();
    }

    try
    {
        await transfer;
        if (stall != Stall.None) throw new Exception($"Unexpected success at {stall}");
    }
    catch (OperationCanceledException) when (stall != Stall.None)
    {
        if (!handler.Stalled.Task.IsCompleted) throw new Exception($"Cancelled before {stall}");
        var elapsed = watch.Elapsed.TotalSeconds;
        if (Math.Abs(elapsed - expectedSeconds) > 2)
            throw new Exception($"Unexpected cancellation time at {stall}: {elapsed:F3}s");
    }

    byte[] expected = stall switch { Stall.None => [11, 22], Stall.Body => [11], _ => [] };
    if (!sink.CanWrite || !sink.ToArray().SequenceEqual(expected) || handler.ContentDisposed != (stall != Stall.Headers))
        throw new Exception($"Check ownership, cleanup and partial output at {stall}");
    Console.WriteLine($"Passed {stall}, caller cancellation {cancelByCaller}, {watch.Elapsed.TotalSeconds:F3}s");
}

sealed class Proxy(HttpClient client)
{
    public async Task Forward(Uri uri, Stream destination, CancellationToken token)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(30));

        using var response = await client.GetAsync(
            uri, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
        response.EnsureSuccessStatusCode();
        await response.Content.CopyToAsync(destination, deadline.Token);
    }
}

enum Stall { None, Headers, Body, Destination }

sealed class Handler(Stall stall) : HttpMessageHandler
{
    public TaskCompletionSource Stalled { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public bool ContentDisposed, BodyComplete;

    public Task PauseAt(Stall point, CancellationToken token)
    {
        if (stall != point) return Task.CompletedTask;
        Stalled.SetResult();
        return Task.Delay(Timeout.Infinite, token);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        await PauseAt(Stall.Headers, token);
        // A timer restarted at headers would expire at 37 seconds in this case.
        if (stall == Stall.Body) await Task.Delay(TimeSpan.FromSeconds(7), token);
        return new(HttpStatusCode.OK) { Content = new Chunks(this) };
    }
}

sealed class Chunks(Handler handler) : HttpContent
{
    protected override bool TryComputeLength(out long length) { length = -1; return false; }

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        SerializeToStreamAsync(stream, context, default);

    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken token)
    {
        await stream.WriteAsync(new byte[] { 11 }, token);
        await handler.PauseAt(Stall.Body, token);
        await stream.WriteAsync(new byte[] { 22 }, token);
        handler.BodyComplete = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) handler.ContentDisposed = true;
        base.Dispose(disposing);
    }
}

sealed class Sink(Handler handler) : MemoryStream
{
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> bytes, CancellationToken token = default)
    {
        if (handler.BodyComplete) throw new Exception("Destination received buffered content");
        await handler.PauseAt(Stall.Destination, token);
        await base.WriteAsync(bytes, token);
    }
}
