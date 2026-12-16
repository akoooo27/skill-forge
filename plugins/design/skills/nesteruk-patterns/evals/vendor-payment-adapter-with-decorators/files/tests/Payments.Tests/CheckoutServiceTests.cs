using Payments;

namespace Payments.Tests;

public class CheckoutServiceTests
{
    [Fact]
    public async Task A_successful_charge_reports_the_transaction()
    {
        var sut = new CheckoutService(new FixedGateway(PaymentResult.Success("tx-1")));

        string message = await sut.PayAsync(10m, "EUR", "tok");

        Assert.Equal("Paid: tx-1", message);
    }

    [Fact]
    public async Task A_failed_charge_reports_the_reason()
    {
        var sut = new CheckoutService(new FixedGateway(PaymentResult.Failure("card expired")));

        string message = await sut.PayAsync(10m, "EUR", "tok");

        Assert.Equal("Payment failed: card expired", message);
    }

    private sealed class FixedGateway(PaymentResult result) : IPaymentGateway
    {
        public Task<PaymentResult> ChargeAsync(Money amount, string cardToken, CancellationToken cancellationToken = default) =>
            Task.FromResult(result);
    }
}
