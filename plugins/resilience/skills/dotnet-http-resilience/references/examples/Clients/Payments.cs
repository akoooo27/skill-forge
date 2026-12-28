using System.Collections.Immutable;
using System.Net;
using System.Text.Json;

namespace Outbound;

public enum Outcome { Unknown, Confirmed, Declined }

// One merchant and one currency in this example. A reference enables lookup, not deduplication.
public sealed record Charge(Guid Reference, long Cents, string? Key, DateTimeOffset RetryUntil);

public sealed record Settlement(Guid Reference, long Cents);

// Serialize once when creating the intent. Each send gets new content over the saved bytes.
public sealed record ChargeRequest(Charge Intent, ImmutableArray<byte> Body)
{
    public static ChargeRequest Create(Charge charge) => new(charge,
        [.. JsonSerializer.SerializeToUtf8Bytes(new { charge.Reference, charge.Cents }, JsonSerializerOptions.Web)]);
}

// Return a claim only after committing it. No transaction spans network I/O.
public interface IChargeRow
{
    (Outcome State, ChargeRequest? Claim) Claim(bool recover, DateTimeOffset now, TimeSpan budget);
    Outcome LostReply();
    Outcome Record(Outcome result);
}

// In-memory stand-in for an atomic, durable claim and outcome record. One row per intent.
public sealed class ChargeRow(Charge charge) : IChargeRow
{
    private readonly ChargeRequest request = ChargeRequest.Create(charge);
    private readonly object gate = new();
    private int sends;
    private bool replyLost;
    private bool reconciling;
    private Outcome state = Outcome.Unknown;

    (Outcome State, ChargeRequest? Claim) IChargeRow.Claim(bool recover, DateTimeOffset now, TimeSpan budget)
    {
        lock (gate)
        {
            if (state != Outcome.Unknown || reconciling || (recover ? sends != 1 : sends != 0))
                return (state, null);
            if (recover && (!replyLost || charge.Key is null))
                return (state, null);
            if (charge.Key is not null && (string.IsNullOrWhiteSpace(charge.Key) || now + budget >= charge.RetryUntil))
                return (state, null);
            replyLost = false;
            sends++; // Commit before I/O. A crash here still needs reconciliation.
            return (state, request);
        }
    }

    Outcome IChargeRow.LostReply()
    {
        lock (gate)
        {
            replyLost = true;
            return state;
        }
    }

    // Supply the authoritative settlement rows for this reference, scoped to this merchant/currency.
    // Once we choose reconciliation, do not issue another POST even if the report is inconclusive.
    public Outcome Reconcile(IReadOnlyList<Settlement> matches)
    {
        lock (gate)
        {
            if (sends == 0 || state != Outcome.Unknown) return state;
            reconciling = true;
            if (SettlementReports.Confirms(matches, charge))
                state = Outcome.Confirmed;
            return state;
        }
    }

    Outcome IChargeRow.Record(Outcome result)
    {
        lock (gate)
        {
            if (state == Outcome.Unknown) state = result;
            return state;
        }
    }
}

public sealed class Payments(IHttpClientFactory factory, TimeProvider clock)
{
    // Recovery is an explicit decision after an ambiguous transient failure.
    public async Task<Outcome> SubmitAsync(IChargeRow row, bool recover, CancellationToken caller)
    {
        caller.ThrowIfCancellationRequested();
        var budget = TimeSpan.FromSeconds(2);
        using var deadline = new CancellationTokenSource(budget, clock);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(caller, deadline.Token);
        var (state, claimed) = row.Claim(recover, clock.GetUtcNow(), budget);
        if (claimed is null) return state;
        using var client = factory.CreateClient("payments");
        using var request = new HttpRequestMessage(HttpMethod.Post, "charges")
        {
            Content = new ByteArrayContent(claimed.Body.ToArray())
            {
                Headers = { ContentType = new("application/json") { CharSet = "utf-8" } }
            }
        };
        if (claimed.Intent.Key is { } key) request.Headers.Add("Idempotency-Key", key);

        Outcome result;
        try
        {
            // This provider defines 201 and 402 as final at headers. The receipt body is optional.
            using var response = await client.SendAsync(request,
                HttpCompletionOption.ResponseHeadersRead, linked.Token);
            result = response.StatusCode switch
            {
                HttpStatusCode.Created => Outcome.Confirmed,
                HttpStatusCode.PaymentRequired => Outcome.Declined,
                _ => Outcome.Unknown
            };
        }
        catch (HttpRequestException ex)
        {
            caller.ThrowIfCancellationRequested();
            // The only failure approved for keyed recovery in this example.
            return ex.HttpRequestError == HttpRequestError.ResponseEnded
                ? row.LostReply() : Outcome.Unknown;
        }
        catch (OperationCanceledException) when (!caller.IsCancellationRequested)
        {
            return Outcome.Unknown;
        }
        // A failure saving a final decision is not a transport failure on the charge.
        return row.Record(result);
    }
}
