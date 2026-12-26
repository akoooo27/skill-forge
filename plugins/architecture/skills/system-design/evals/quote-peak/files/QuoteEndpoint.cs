app.MapPost("/quote", async (QuoteInput input, QuoteService service,
    HttpContext context) =>
{
    var quote = await service.BuildAsync(input, CancellationToken.None);
    return Results.Ok(quote);
});

// In QuoteService. MaxAttempts is sampled once per handler invocation.
public async Task<Quote> BuildAsync(QuoteInput input, CancellationToken ct)
{
    var maxAttempts = settings.CurrentValue.MaxAttempts;
    await using var connection = new SqlConnection(connectionString);
    using (var acquire = CancellationTokenSource.CreateLinkedTokenSource(ct))
    {
        acquire.CancelAfter(150);
        await connection.OpenAsync(acquire.Token);
    }
    var rules = await ReadRulesAsync(connection, input, ct);
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            var assessment = await risk.SendOnceAsync(input, ct);
            return Price(input, rules, assessment);
        }
        catch (RiskTransientException) when (attempt < maxAttempts)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(40), ct);
        }
    }
}

// SendOnceAsync contract: each call makes a fresh HTTP request and gets a 180 ms timeout linked to ct, covering response body reads. A local timeout or risk HTTP 503 becomes RiskTransientException. Caller cancellation propagates as cancellation. HttpClient.Timeout is infinite and there are no delegating-handler retries. Acquisition cancellations and terminal risk failures map to HTTP 503 if the response can still be sent.
