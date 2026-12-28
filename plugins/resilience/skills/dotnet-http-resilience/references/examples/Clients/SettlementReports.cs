using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Outbound;

public static class SettlementReports
{
    private const int ReportLimit = 4096;

    internal static bool Confirms(IReadOnlyList<Settlement>? rows, Charge pending) =>
        rows is [{ } match] && match.Reference == pending.Reference && match.Cents == pending.Cents;

    // This provider promises a complete UTF-8 JSON array of final settlements on 200 only.
    // It has one account, operation and currency. Other contracts need their own proof.
    private static readonly JsonSerializerOptions ReportJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static async Task<Outcome> LookupAsync(HttpClient client, Charge pending, CancellationToken ct)
    {
        try
        {
            using var response = await client.GetAsync($"settlements/{pending.Reference}",
                HttpCompletionOption.ResponseHeadersRead, ct);
            var headers = response.Content.Headers;
            if (response.StatusCode != HttpStatusCode.OK || headers.Contains("Content-Range") ||
                !string.Equals(headers.ContentType?.MediaType, "application/json", StringComparison.OrdinalIgnoreCase) ||
                (headers.ContentType?.CharSet is { } encoding &&
                 !string.Equals(encoding.Trim('"'), "utf-8", StringComparison.OrdinalIgnoreCase)))
                return Outcome.Unknown;

            await response.Content.LoadIntoBufferAsync(ReportLimit, ct);
            // An upstream handler may already have buffered the body before our limit applied.
            if (headers.ContentLength > ReportLimit) return Outcome.Unknown;
            var body = await response.Content.ReadAsByteArrayAsync(ct);
            if (body.Length > ReportLimit || (headers.ContentLength is long expected && body.Length != expected))
                return Outcome.Unknown;
            var rows = JsonSerializer.Deserialize<Settlement[]>(body, ReportJson);
            return Confirms(rows, pending) ? Outcome.Confirmed : Outcome.Unknown;
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException)
        {
            // The durable lookup-only state survives an unusable report. Never infer a decline.
            ct.ThrowIfCancellationRequested();
            return Outcome.Unknown;
        }
    }
}
