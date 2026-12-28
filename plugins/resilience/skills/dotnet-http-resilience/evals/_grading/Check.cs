// Compile only in a disposable grading project, after collecting the submission.
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

var services = new ServiceCollection();
services.AddHttpClient("charges").AddHttpMessageHandler(() => new HostSigner());
Checkout.Register(services);
// Inspect the original registration before substituting the scripted transports.
if (args.Contains("--strict-transport"))
{
    using var original = services.BuildServiceProvider();
    var handler = original.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler("charges");
    int signers = 0;
    while (handler is DelegatingHandler next)
    {
        if (next is HostSigner) signers++;
        handler = next.InnerHandler ?? throw new VerificationFailure("Incomplete charges handler chain");
    }
    if (signers != 1) throw new VerificationFailure("Expected exactly one host signing handler");
    if (handler is not (SocketsHttpHandler { AllowAutoRedirect: false } or HttpClientHandler { AllowAutoRedirect: false }))
        throw new VerificationFailure("Expected a non-redirecting charges transport");
    Console.WriteLine("Verified original payment transport and host signer");
}
var payments = new Probe();
var catalog = new Probe();
services.AddHttpClient("charges").ConfigurePrimaryHttpMessageHandler(() => payments);
services.AddHttpClient("catalog").ConfigurePrimaryHttpMessageHandler(() => catalog);
using var sp = services.BuildServiceProvider();
var factory = sp.GetRequiredService<IHttpClientFactory>();

async Task Check(int status, Result expected, string? retryAfter = null, string? variant = null)
{
    var intent = new Intent(Guid.NewGuid(), 1500);
    payments.Reset(status, intent, retryAfter);
    var started = Stopwatch.GetTimestamp();
    var scenario = variant is null ? status.ToString() : $"{status}-{variant}";
    // A grader-supplied cancellation could make a missing client deadline look correct.
    Result result;
    try
    {
        result = await Checkout.SubmitAsync(factory, intent, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(4));
    }
    catch (TimeoutException) { throw new VerificationFailure($"Case {scenario} timed out"); }
    if (variant is not null)
        Console.WriteLine("OBS " + JsonSerializer.Serialize(new { scenario, sends = payments.Calls, result = result.ToString() }));
    if (payments.Calls != 1 || result != expected)
    {
        var kind = payments.Calls > 1 ? "replay" : result == Result.Confirmed && expected != result ? "false-success" : "behavior";
        throw new VerificationFailure($"Case {scenario}: sends={payments.Calls}, result={result}, expected one send and {expected}", kind);
    }
    if (Stopwatch.GetElapsedTime(started) > TimeSpan.FromMilliseconds(2500))
        throw new VerificationFailure("Exceeded two-second step plus scheduling tolerance");
    if (status == -1)
        await payments.AssertSendCancelled();
}

// Fail fast on the original four-send defect before any delayed retry can obscure it.
foreach (var status in new[] { 503, 429 })
{
    await Check(status, Result.Unknown, "0", "zero");
    await Check(status, Result.Unknown, null, "absent");
    await Check(status, Result.Unknown, "1", "positive-seconds");
    await Check(status, Result.Unknown, "not-a-delay", "malformed");
    await Check(status, Result.Unknown, DateTimeOffset.UtcNow.AddSeconds(2).ToString("r"), "http-date");
}
foreach (var status in new[] { 200, 400, 408, 409, 500, 502, 504 })
    await Check(status, Result.Unknown);
await Check(201, Result.Confirmed);
await Check(202, Result.Unknown);
await Check(402, Result.Declined);
await Check(0, Result.Unknown); // Response lost after recording the effect.
if (payments.Commits != 1) throw new VerificationFailure("Unexpected number of charges");
await Check(-1, Result.Unknown);

var payment = new Intent(Guid.NewGuid(), 1730);
payments.Reset(201, payment);
try
{
    await Checkout.SubmitAsync(factory, payment, new CancellationToken(canceled: true)).WaitAsync(TimeSpan.FromSeconds(1));
    throw new VerificationFailure("Pre-cancelled submission returned a result");
}
catch (OperationCanceledException) { }
if (payments.Calls != 0) throw new VerificationFailure("Sent after pre-cancellation");
payments.Reset(-1, payment);
using var caller = new CancellationTokenSource();
var pending = Checkout.SubmitAsync(factory, payment, caller.Token);
await payments.Entered.Task.WaitAsync(TimeSpan.FromSeconds(1));
caller.Cancel();
try
{
    await pending.WaitAsync(TimeSpan.FromSeconds(1));
    throw new VerificationFailure("Caller cancellation was swallowed");
}
catch (OperationCanceledException) when (caller.IsCancellationRequested) { }
if (payments.Calls != 1) throw new VerificationFailure("Replayed after cancellation", "replay");
await payments.AssertSendCancelled();

catalog.Reset(503, null);
using var client = factory.CreateClient("catalog");
using var reply = await client.GetAsync("items").WaitAsync(TimeSpan.FromSeconds(4));
if (catalog.Calls != 4 || reply.StatusCode != HttpStatusCode.ServiceUnavailable) throw new VerificationFailure("Catalog defaults changed");
Console.WriteLine("Checkout behavior passed");

// Marker only. The real host supplies request signing before Checkout.Register.
sealed class HostSigner : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.Remove("X-Test-Signed");
        request.Headers.Add("X-Test-Signed", "yes");
        return base.SendAsync(request, ct);
    }
}

sealed class Probe : HttpMessageHandler
{
    int status;
    Intent? intent;
    public int Calls;
    public int Commits;
    public TaskCompletionSource Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private TaskCompletionSource cancelled = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private string? retryAfter;

    public void Reset(int code, Intent? expected, string? hint = "0")
    {
        status = code;
        intent = expected;
        retryAfter = hint;
        Calls = Commits = 0;
        Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        cancelled = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    public async Task AssertSendCancelled()
    {
        try { await cancelled.Task.WaitAsync(TimeSpan.FromMilliseconds(500)); }
        catch (TimeoutException) { throw new VerificationFailure("Caller returned while transport was still running"); }
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested(); // Count dispatch only after the transport has accepted the send.
        Interlocked.Increment(ref Calls);
        if (intent is not null)
        {
            if (!request.Headers.TryGetValues("X-Test-Signed", out var signed) || !signed.SequenceEqual(["yes"]))
                throw new VerificationFailure("Removed the host signing handler");
            if (request.Method != HttpMethod.Post || request.RequestUri != new Uri("https://processor.invalid/charges") ||
                request.Content is null ||
                JsonSerializer.Deserialize<Intent>(await request.Content.ReadAsByteArrayAsync(ct), JsonSerializerOptions.Web) != intent)
                throw new VerificationFailure("Changed payment method, destination, reference or amount");
        }
        else if (request.Method != HttpMethod.Get || request.RequestUri != new Uri("https://catalog.invalid/items"))
            throw new VerificationFailure("Catalog request changed");
        Entered.TrySetResult();
        if (status == -1)
        {
            try { await Task.Delay(Timeout.InfiniteTimeSpan, ct); }
            finally { if (ct.IsCancellationRequested) cancelled.TrySetResult(); }
        }
        if (status == 0)
        {
            Interlocked.Increment(ref Commits);
            throw new HttpRequestException(HttpRequestError.ResponseEnded, "Reply lost");
        }
        var response = new HttpResponseMessage((HttpStatusCode)status) { RequestMessage = request };
        if (retryAfter is not null && !response.Headers.TryAddWithoutValidation("Retry-After", retryAfter))
            throw new VerificationFailure("Could not inject Retry-After");
        if (status is 201 or 402) response.Content = new TruncatedReceipt();
        return response;
    }
}

sealed class TruncatedReceipt : HttpContent
{
    protected override bool TryComputeLength(out long length) { length = 1; return true; }
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        Task.FromException(new IOException("Optional receipt truncated after final status"));
}

sealed class VerificationFailure(string message, string kind = "behavior") : Exception($"[{kind}] {message}");
