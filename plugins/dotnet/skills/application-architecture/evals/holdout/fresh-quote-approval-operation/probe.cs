using QuoteDesk.Application;
using QuoteDesk.Domain;

static void Expect<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T) { return; }
    throw new Exception($"Expected {typeof(T).Name}.");
}

var now = new DateTimeOffset(2026, 4, 5, 12, 0, 0, TimeSpan.Zero);
var service = new QuoteApprovalService(new FixedClock(now));
var quote = Quote.Create(Guid.NewGuid(), 123.45m, now.AddMinutes(1));
var returned = service.Approve(quote, "  Riley  ");
if (!ReferenceEquals(returned, quote) || quote.Status != QuoteStatus.Approved || quote.Total != 123.45m || quote.ApprovedBy != "Riley" || quote.ApprovedAt != now)
    throw new Exception("Approval did not preserve and record the expected quote fields.");
Expect<InvalidOperationException>(() => service.Approve(quote, "another"));
if (quote.ApprovedBy != "Riley" || quote.ApprovedAt != now) throw new Exception("History changed.");
Expect<ArgumentException>(() => service.Approve(Quote.Create(Guid.NewGuid(), 10m, now.AddMinutes(1)), " "));
var expired = Quote.Create(Guid.NewGuid(), 10m, now);
Expect<InvalidOperationException>(() => service.Approve(expired, "Riley"));
Expect<ArgumentOutOfRangeException>(() => Quote.Create(Guid.NewGuid(), 0m, now.AddMinutes(1)));
if (expired.Status != QuoteStatus.Pending || expired.ApprovedBy != null || expired.ApprovedAt != null)
    throw new Exception("Rejection changed state.");
Console.WriteLine("PROBE_OK");

sealed class FixedClock(DateTimeOffset utcNow) : IClock
{
    public DateTimeOffset UtcNow { get; } = utcNow;
}
