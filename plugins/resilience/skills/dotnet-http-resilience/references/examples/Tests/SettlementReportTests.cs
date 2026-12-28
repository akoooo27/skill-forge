using System.Net;
using System.Text;

namespace Outbound.Tests;

public class SettlementReportTests
{
    private static readonly Charge Pending = new(Guid.NewGuid(), 4200, "demo-key", default);
    private static string Match => $$"""{"reference":"{{Pending.Reference}}","cents":4200}""";

    [Theory]
    [InlineData(200, Outcome.Confirmed)]
    [InlineData(201, Outcome.Unknown)]
    [InlineData(202, Outcome.Unknown)]
    [InlineData(206, Outcome.Unknown)]
    [InlineData(404, Outcome.Unknown)]
    [InlineData(503, Outcome.Unknown)]
    public async Task Only_a_final_report_can_confirm_matching_fields(int status, Outcome expected)
    {
        var response = new HttpResponseMessage((HttpStatusCode)status)
        {
            Content = new StringContent($"[{Match}]", Encoding.UTF8, "application/json")
        };
        Assert.Equal(expected, await Lookup(response));
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("missing field")]
    [InlineData("multiple")]
    [InlineData("null row")]
    [InlineData("mismatched amount")]
    [InlineData("mismatched reference")]
    [InlineData("duplicate field")]
    [InlineData("pending field")]
    [InlineData("malformed")]
    [InlineData("oversize")]
    [InlineData("already buffered")]
    [InlineData("wrong length")]
    [InlineData("wrong type")]
    [InlineData("wrong encoding")]
    [InlineData("partial")]
    public async Task A_200_alone_cannot_establish_settlement(string scenario)
    {
        string body = scenario switch
        {
            "empty" => "[]",
            "missing field" => $$"""[{"reference":"{{Pending.Reference}}"}]""",
            "multiple" => $"[{Match},{Match}]",
            "null row" => "[null]",
            "mismatched amount" => $"[{Match.Replace(":4200", ":4201")}]",
            "mismatched reference" => $"[{Match.Replace(Pending.Reference.ToString(), Guid.Empty.ToString())}]",
            "duplicate field" => $$"""[{"cents":1,"reference":"{{Pending.Reference}}","cents":4200}]""",
            "pending field" => $$"""[{"reference":"{{Pending.Reference}}","cents":4200,"state":"pending"}]""",
            "malformed" => $"[{Match}",
            "oversize" or "already buffered" => $"[{Match}]" + new string(' ', 4096),
            _ => $"[{Match}]"
        };
        var content = new StringContent(body, Encoding.UTF8, scenario == "wrong type" ? "text/plain" : "application/json");
        if (scenario == "wrong length") content.Headers.ContentLength = body.Length + 1;
        if (scenario == "already buffered") await content.LoadIntoBufferAsync();
        if (scenario == "wrong encoding") content.Headers.ContentType!.CharSet = "utf-16";
        if (scenario == "partial") content.Headers.ContentRange = new(0, body.Length - 1, body.Length + 1);
        Assert.Equal(Outcome.Unknown, await Lookup(new(HttpStatusCode.OK) { Content = content }));
    }

    [Fact]
    public async Task An_interrupted_lookup_does_not_settle_the_payment()
    {
        var wire = new Wire((_, _) => throw new HttpRequestException(HttpRequestError.ResponseEnded, "Lost report"));
        using var lab = new Lab("payments", wire);
        using var client = lab.Factory.CreateClient("payments");
        Assert.Equal(Outcome.Unknown, await SettlementReports.LookupAsync(client, Pending, CancellationToken.None));
        Assert.Equal(1, wire.Attempts);
    }

    [Fact]
    public async Task Cancellation_reaches_the_lookup_and_remains_cancellation()
    {
        using var caller = new CancellationTokenSource();
        var wire = new Wire((_, ct) =>
        {
            caller.Cancel();
            return Task.FromCanceled<HttpResponseMessage>(ct);
        });
        using var lab = new Lab("payments", wire);
        using var client = lab.Factory.CreateClient("payments");
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => SettlementReports.LookupAsync(client, Pending, caller.Token));
        Assert.Equal(1, wire.Attempts);
    }

    private static async Task<Outcome> Lookup(HttpResponseMessage response)
    {
        var wire = new Wire((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal($"/settlements/{Pending.Reference}", request.RequestUri!.AbsolutePath);
            return Task.FromResult(response);
        });
        using var lab = new Lab("payments", wire);
        using var client = lab.Factory.CreateClient("payments");
        var outcome = await SettlementReports.LookupAsync(client, Pending, default);
        Assert.Equal(1, wire.Attempts);
        return outcome;
    }
}
