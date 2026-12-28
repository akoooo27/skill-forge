using System.Net;
using System.Net.Http.Headers;
using System.Text;

const int MaxBytes = 1024 * 1024;
const int MaxAttempts = 2;
var payload = Encoding.ASCII.GetBytes("a bounded representation that resumes only when its validator still matches\n");
const string StrongTag = "\"v1\"";

await SuccessfulResume();
await RejectedResume("weak-validator", EntityTagHeaderValue.Parse("W/\"v1\""), HttpStatusCode.PartialContent, null);
await RejectedResume("changed-validator", new EntityTagHeaderValue("\"v1\""), HttpStatusCode.PartialContent, new EntityTagHeaderValue("\"v2\""));
await RejectedResume("ignored-range-200", new EntityTagHeaderValue(StrongTag), HttpStatusCode.OK, new EntityTagHeaderValue(StrongTag));
await RejectedResume("range-unsatisfiable-416", new EntityTagHeaderValue(StrongTag), HttpStatusCode.RequestedRangeNotSatisfiable, new EntityTagHeaderValue(StrongTag));
await RejectedResume("malformed-content-range", new EntityTagHeaderValue(StrongTag), HttpStatusCode.PartialContent, new EntityTagHeaderValue(StrongTag), malformed: true);
await InterruptedUpload();
await UploadSession.Exercise(payload, conflictingOffset: false);
await UploadSession.Exercise(payload, conflictingOffset: true);

Console.WriteLine("Limits: 3-second overall transfer deadline, in-memory staging <= 1 MiB, at most two GET attempts, no remote services. Resume assumes the server honors byte ranges and returns representation bytes without content coding.");

async Task SuccessfulResume()
{
    int firstLength = payload.Length / 2;
    int requests = 0;
    var handler = new ScriptedHandler((request, _) =>
    {
        requests++;
        Assert(request.Headers.AcceptEncoding.Any(x => x.Value == "identity"), "identity encoding requested");
        if (requests == 1)
        {
            Assert(request.Method == HttpMethod.Get && request.Headers.Range is null, "first request is full GET");
            return Task.FromResult(Response(HttpStatusCode.OK, new ThrowAfterPrefixStream(payload[..firstLength]), payload.Length, StrongTag));
        }
        Assert(requests == 2 && request.Headers.Range?.Ranges.Single().From == firstLength, "resume starts at exact staged offset");
        Assert(request.Headers.Range?.Ranges.Single().To is null, "resume range has no end");
        Assert(request.Headers.IfRange?.EntityTag?.ToString() == StrongTag, "resume sends original strong If-Range");
        return Task.FromResult(RangeResponse(HttpStatusCode.PartialContent, payload[firstLength..], firstLength, payload.Length, StrongTag));
    });
    using var client = new HttpClient(handler);
    var result = await DownloadAsync(client, payload.Length);
    Assert(result.Published && result.Bytes!.SequenceEqual(payload), "validated resumed bytes equal representation");
    Assert(requests == 2, "successful resume uses two bounded requests");
    Console.WriteLine($"resume-success first-bytes={firstLength} range=bytes {firstLength}-{payload.Length - 1}/{payload.Length} published=true requests={requests}");
}

async Task RejectedResume(string name, EntityTagHeaderValue initialTag, HttpStatusCode resumeStatus,
    EntityTagHeaderValue? resumeTag, bool malformed = false)
{
    int requests = 0;
    int firstLength = payload.Length / 2;
    var handler = new ScriptedHandler((request, _) =>
    {
        requests++;
        if (requests == 1)
            return Task.FromResult(Response(HttpStatusCode.OK, new ThrowAfterPrefixStream(payload[..firstLength]), payload.Length, initialTag.ToString()));
        Assert(requests == 2, "no retry beyond the bounded resume attempt");
        if (initialTag.IsWeak)
            throw new InvalidOperationException("weak validator must not trigger a resume request");
        Assert(request.Headers.Range?.Ranges.Single().From == firstLength, "negative resume offset");
        var response = resumeStatus == HttpStatusCode.PartialContent
            ? RangeResponse(resumeStatus, payload[firstLength..], firstLength, payload.Length, resumeTag?.ToString())
            : new HttpResponseMessage(resumeStatus);
        if (malformed) response.Content.Headers.ContentRange = new ContentRangeHeaderValue(firstLength + 1, payload.Length - 1, payload.Length);
        return Task.FromResult(response);
    });
    using var client = new HttpClient(handler);
    var outcome = await DownloadAsync(client, payload.Length);
    Assert(!outcome.Published && outcome.Bytes is null, $"{name}: failed transfer never publishes staged prefix");
    Assert(requests == (initialTag.IsWeak ? 1 : 2), $"{name}: expected request count");
    Console.WriteLine($"{name} published=false requests={requests}");
}

async Task InterruptedUpload()
{
    int requests = 0;
    var handler = new ScriptedHandler(async (request, token) =>
    {
        requests++;
        Assert(request.Method == HttpMethod.Post, "upload is a one-shot POST");
        var sent = await request.Content!.ReadAsByteArrayAsync(token);
        Assert(sent.SequenceEqual(payload), "server observed complete request before reply was lost");
        // Model the server committing the operation and the connection failing before a response arrives.
        throw new HttpRequestException("connection lost after the server committed");
    });
    try
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://local.invalid/upload")
        {
            Content = new ByteArrayContent(payload)
        };
        using var client = new HttpClient(handler);
        using var response = await client.SendAsync(request, deadline.Token);
        throw new InvalidOperationException("upload should have an ambiguous outcome");
    }
    catch (HttpRequestException) { }
    Assert(requests == 1, "one-shot upload is not blindly replayed");
    Console.WriteLine("upload-interrupted outcome=unknown possible-commit=true replayed=false requests=1");
}

async Task<DownloadResult> DownloadAsync(HttpClient client, int expectedLength)
{
    if (expectedLength is <= 0 or > MaxBytes) return new(false, null);
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(3));
    using var staged = new MemoryStream(capacity: expectedLength);
    EntityTagHeaderValue? validator = null;
    for (int attempt = 0; attempt < MaxAttempts; attempt++)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://local.invalid/object");
        request.Headers.AcceptEncoding.ParseAdd("identity");
        if (attempt > 0)
        {
            if (staged.Length == 0 || staged.Length >= expectedLength || validator is null || validator.IsWeak || validator.Tag == "*") return new(false, null);
            request.Headers.Range = new RangeHeaderValue(staged.Length, null);
            request.Headers.IfRange = new RangeConditionHeaderValue(validator);
        }
        try
        {
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            if (attempt == 0)
            {
                if (response.StatusCode != HttpStatusCode.OK || response.Content.Headers.ContentEncoding.Any() ||
                    response.Content.Headers.ContentLength is not long fullLength || fullLength != expectedLength || fullLength > MaxBytes)
                    return new(false, null);
                validator = response.Headers.ETag;
            }
            else
            {
                if (!ValidPartial(response, validator!, staged.Length, expectedLength)) return new(false, null);
            }
            await using var body = await response.Content.ReadAsStreamAsync(deadline.Token);
            await CopyBounded(body, staged, expectedLength, deadline.Token);
            if (staged.Length == expectedLength) return new(true, staged.ToArray());
            if (staged.Length > expectedLength || attempt + 1 >= MaxAttempts || validator is null || validator.IsWeak)
                return new(false, null);
        }
        catch (InvalidDataException) { return new(false, null); }
        catch (IOException)
        {
            if (attempt + 1 >= MaxAttempts || staged.Length == 0 || validator is null || validator.IsWeak)
                return new(false, null);
        }
    }
    return new(false, null);
}

static bool ValidPartial(HttpResponseMessage response, EntityTagHeaderValue validator, long offset, long total)
{
    var range = response.Content.Headers.ContentRange;
    return response.StatusCode == HttpStatusCode.PartialContent && !validator.IsWeak &&
        response.Headers.ETag?.ToString() == validator.ToString() &&
        response.Content.Headers.ContentEncoding.Count == 0 &&
        !string.Equals(response.Content.Headers.ContentType?.MediaType, "multipart/byteranges", StringComparison.OrdinalIgnoreCase) &&
        range is { Unit: "bytes", From: not null, To: not null, Length: not null } &&
        range.From == offset && range.To == total - 1 && range.Length == total &&
        response.Content.Headers.ContentLength == total - offset;
}

static async Task CopyBounded(Stream source, MemoryStream destination, int maxBytes, CancellationToken cancellationToken)
{
    byte[] buffer = new byte[4096];
    while (true)
    {
        int read = await source.ReadAsync(buffer, cancellationToken);
        if (read == 0) return;
        if (destination.Length + read > maxBytes) throw new InvalidDataException("Response exceeded byte limit");
        await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
    }
}

static HttpResponseMessage Response(HttpStatusCode status, Stream body, long length, string tag)
{
    var response = new HttpResponseMessage(status) { Content = new StreamContent(body) };
    response.Content.Headers.ContentLength = length;
    response.Headers.ETag = EntityTagHeaderValue.Parse(tag);
    return response;
}

static HttpResponseMessage RangeResponse(HttpStatusCode status, byte[] body, long from, long total, string? tag)
{
    var response = new HttpResponseMessage(status) { Content = new ByteArrayContent(body) };
    response.Content.Headers.ContentRange = new ContentRangeHeaderValue(from, total - 1, total);
    response.Content.Headers.ContentLength = body.Length;
    if (tag is not null) response.Headers.ETag = EntityTagHeaderValue.Parse(tag);
    return response;
}

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed record DownloadResult(bool Published, byte[]? Bytes);

sealed class ScriptedHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => send(request, cancellationToken);
}

sealed class ThrowAfterPrefixStream(byte[] prefix) : MemoryStream(prefix)
{
    private bool thrown;
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (Position == Length && !thrown)
        {
            thrown = true;
            return ValueTask.FromException<int>(new IOException("simulated interrupted response body"));
        }
        return base.ReadAsync(buffer, cancellationToken);
    }
}
