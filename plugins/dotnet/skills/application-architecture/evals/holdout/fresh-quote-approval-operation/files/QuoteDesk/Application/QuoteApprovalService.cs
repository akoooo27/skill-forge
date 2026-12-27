using QuoteDesk.Domain;

namespace QuoteDesk.Application;

public sealed class QuoteApprovalService(IClock clock)
{
    private readonly IClock _clock = clock;
    public Quote Approve(Quote quote, string approver)
    {
        ArgumentNullException.ThrowIfNull(quote);
        quote.Approve(approver, DateTimeOffset.UtcNow);
        return quote;
    }
}
