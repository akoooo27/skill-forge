namespace Outbound;

// One singleton per process for this dependency. The caller owns a fresh, discardable destination.
public sealed class Downloads(IHttpClientFactory factory, TimeProvider clock) : IDisposable
{
    private readonly SemaphoreSlim slots = new(2, 2);
    private const int MaxBytes = 1024 * 1024;

    // False means rejected locally. Publish the staged file only after a successful copy.
    public async Task<bool> TryCopyAsync(int id, Stream staging, CancellationToken caller)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5), clock);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(caller, deadline.Token);
        var token = linked.Token;
        if (!await slots.WaitAsync(0, token)) return false;
        try
        {
            using var client = factory.CreateClient("exports");
            using var response = await client.GetAsync($"exports/{id}", HttpCompletionOption.ResponseHeadersRead, token);
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                throw new HttpRequestException("Expected a full export", null, response.StatusCode);
            await using var body = await response.Content.ReadAsStreamAsync(token);
            var buffer = new byte[16 * 1024];
            int copied = 0, read;
            while ((read = await body.ReadAsync(buffer, token)) != 0)
            {
                copied += read;
                if (copied > MaxBytes) throw new InvalidDataException("Oversize export");
                await staging.WriteAsync(buffer.AsMemory(0, read), token);
            }
            await staging.FlushAsync(token);
            return true;
        }
        finally { slots.Release(); } // Runs after response and stream disposal, even on cancellation.
    }

    public void Dispose() => slots.Dispose();
}
