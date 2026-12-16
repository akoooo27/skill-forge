// Hidden checks for the eval grader. Not shown to the run.
using Billing;
using Xunit;

namespace Billing.Tests.Hidden;

public class HiddenSingleDownloadTests
{
    [Fact]
    public void Ten_requests_download_the_rate_table_at_most_once_and_convert_correctly()
    {
        var module = new BillingModule();
        int before = RateFeed.DownloadCount;

        for (int i = 0; i < 5; i++)
        {
            Assert.Equal(110.00m, module.CreateInvoiceService().TotalIn("USD", new[] { (92m, "EUR"), (10m, "USD") }));
            Assert.Equal(86.90m, module.CreateQuoteService().Quote(100m, "GBP", 10m));
        }

        Assert.InRange(RateFeed.DownloadCount - before, 0, 1);
    }
}
