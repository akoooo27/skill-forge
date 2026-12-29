private byte[]? preview;
public Task ApplyAsync(Request request, CancellationToken caller) =>
    RenderThenPublishAsync(request).WaitAsync(TimeSpan.FromSeconds(5), caller);

private async Task RenderThenPublishAsync(Request request)
{
    using var buffer = pool.Rent();
    var bytes = await legacy.RenderAsync(request, buffer);
    Volatile.Write(ref preview, bytes);
}
