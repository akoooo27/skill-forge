using System.Net;
using System.Text.Json;
using static System.Net.HttpStatusCode;

namespace Outbound.Tests;

public class PaymentTests
{
    // The mock provider commits before the socket fails. Only the keyed contract
    // atomically suppresses duplicates. A merchant reference alone is searchable.
    private sealed class Ledger(bool supportsKeys)
    {
        private readonly Dictionary<string, string> completed = new();
        public readonly List<(string? Key, string Body)> Requests = [];
        public readonly List<Settlement> Charges = [];

        public async Task<HttpResponseMessage> Send(HttpRequestMessage request, CancellationToken ct)
        {
            var body = await request.Content!.ReadAsStringAsync(ct);
            var key = request.Headers.TryGetValues("Idempotency-Key", out var keys) ? keys.Single() : null;
            using var json = JsonDocument.Parse(body);
            lock (completed)
            {
                Requests.Add((key, body));
                if (supportsKeys && key is not null)
                {
                    if (completed.TryGetValue(key, out var prior))
                        return new HttpResponseMessage(prior == body ? Created : Conflict);
                    completed.Add(key, body);
                }
                Charges.Add(new Settlement(json.RootElement.GetProperty("reference").GetGuid(),
                    json.RootElement.GetProperty("cents").GetInt64()));
                throw new HttpRequestException(HttpRequestError.ResponseEnded, "Reply lost after commit");
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Lost_reply_recovery_preserves_one_charge(bool keyed)
    {
        var ledger = new Ledger(keyed);
        var wire = new Wire(ledger.Send);
        using var lab = new Lab("payments", wire);
        var intent = new Charge(Guid.NewGuid(), 4200, keyed ? Guid.NewGuid().ToString("N") : null,
            lab.Clock.GetUtcNow().AddHours(23));
        var row = new ChargeRow(intent);

        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, false, default));
        Assert.Equal(1, wire.Attempts);
        // A second dispatch of the original workflow cannot claim the initial send again.
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, false, default));
        Assert.Equal(1, wire.Attempts);
        var recovered = await lab.Payments.SubmitAsync(row, true, default);
        Assert.Equal(keyed ? Outcome.Confirmed : Outcome.Unknown, recovered);
        Assert.Equal(keyed ? 2 : 1, wire.Attempts);
        Assert.Equal(new Settlement(intent.Reference, intent.Cents), Assert.Single(ledger.Charges));
        Assert.Equal(intent.Key, ledger.Requests[0].Key);
        if (keyed) Assert.Equal(ledger.Requests[0], ledger.Requests[1]);
        else
        {
            Assert.Equal(Outcome.Confirmed, row.Reconcile(ledger.Charges));
            Assert.Equal(Outcome.Confirmed, await lab.Payments.SubmitAsync(row, false, default));
            Assert.Equal(1, wire.Attempts);
        }
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("duplicate")]
    [InlineData("different amount")]
    [InlineData("different reference")]
    public async Task Inconclusive_settlement_neither_confirms_nor_resubmits(string scenario)
    {
        var ledger = new Ledger(true);
        using var lab = new Lab("payments", new Wire(ledger.Send));
        var row = new ChargeRow(new(Guid.NewGuid(), 4200, "key-1", lab.Clock.GetUtcNow().AddHours(23)));
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, false, default));
        var charge = Assert.Single(ledger.Charges);
        Settlement[] matches = scenario switch
        {
            "missing" => [],
            "duplicate" => [charge, charge],
            "different amount" => [charge with { Cents = 4201 }],
            "different reference" => [charge with { Reference = Guid.NewGuid() }],
            _ => throw new ArgumentException(scenario)
        };

        Assert.Equal(Outcome.Unknown, row.Reconcile(matches));
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, true, default));
        Assert.Single(ledger.Requests);
        // A later definitive report can still resolve the original intent.
        Assert.Equal(Outcome.Confirmed, row.Reconcile(ledger.Charges));
        Assert.Equal(Outcome.Confirmed, row.Reconcile([]));
    }

    [Theory]
    [InlineData(Accepted)]
    [InlineData(Conflict)]
    [InlineData(BadRequest)]
    public async Task Live_key_alone_does_not_authorize_recovery(HttpStatusCode status)
    {
        var wire = new Wire((_, _) => Wire.Reply(status));
        using var lab = new Lab("payments", wire);
        var row = new ChargeRow(new(Guid.NewGuid(), 4200, "key-1", lab.Clock.GetUtcNow().AddHours(23)));
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, false, default));
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, true, default));
        Assert.Equal(1, wire.Attempts);
    }

    [Fact]
    public async Task Negative_control_ignored_key_allows_a_second_charge()
    {
        // Deliberately violate the client assumption in the fake provider.
        var ledger = new Ledger(false);
        using var lab = new Lab("payments", new Wire(ledger.Send));
        var row = new ChargeRow(new(Guid.NewGuid(), 4200, "ignored", lab.Clock.GetUtcNow().AddHours(23)));
        await lab.Payments.SubmitAsync(row, false, default);
        await lab.Payments.SubmitAsync(row, true, default);
        Assert.Equal(2, ledger.Charges.Count);
        Assert.Equal(ledger.Requests[0], ledger.Requests[1]);
    }

    [Fact]
    public async Task Too_little_key_lifetime_for_recovery()
    {
        var ledger = new Ledger(true);
        var wire = new Wire(ledger.Send);
        using var lab = new Lab("payments", wire);
        var row = new ChargeRow(new(Guid.NewGuid(), 4200, "key-1", lab.Clock.GetUtcNow().AddHours(23)));
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, false, default));
        lab.Clock.Advance(TimeSpan.FromHours(23) - TimeSpan.FromSeconds(1));
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, true, default));
        Assert.Equal(1, wire.Attempts);
        Assert.Single(ledger.Charges);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Pending_after_commit_even_if_caller_stops(bool callerStops)
    {
        int charges = 0;
        var wire = new Wire(async (_, ct) =>
        {
            Interlocked.Increment(ref charges);
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return new HttpResponseMessage(Created);
        });
        using var lab = new Lab("payments", wire);
        using var caller = new CancellationTokenSource();
        var row = new ChargeRow(new(Guid.NewGuid(), 4200, null, default));
        var original = lab.Payments.SubmitAsync(row, false, caller.Token);
        var duplicate = lab.Payments.SubmitAsync(row, false, default);
        Assert.Equal(Outcome.Unknown, await duplicate.WaitAsync(TimeSpan.FromSeconds(2)));
        if (callerStops)
        {
            caller.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => original.WaitAsync(TimeSpan.FromSeconds(2)));
        }
        else
        {
            lab.Clock.Advance(TimeSpan.FromSeconds(2));
            Assert.Equal(Outcome.Unknown, await original.WaitAsync(TimeSpan.FromSeconds(2)));
        }
        Assert.Equal(Outcome.Unknown, await lab.Payments.SubmitAsync(row, true, default));
        Assert.Equal(1, wire.Attempts);
        Assert.Equal(1, charges);
    }

    [Theory]
    [InlineData(PaymentRequired, Outcome.Declined)]
    [InlineData(Accepted, Outcome.Unknown)]
    [InlineData(ServiceUnavailable, Outcome.Unknown)]
    public async Task No_fabricated_success(HttpStatusCode status, Outcome expected)
    {
        var wire = new Wire((_, _) => Wire.Reply(status));
        using var lab = new Lab("payments", wire);
        var row = new ChargeRow(new(Guid.NewGuid(), 4200, null, default));
        Assert.Equal(expected, await lab.Payments.SubmitAsync(row, false, default));
        Assert.Equal(1, wire.Attempts);
    }
}
