namespace Payments;

public sealed class CheckoutService(IPaymentGateway gateway)
{
    public async Task<string> PayAsync(decimal amount, string currency, string cardToken, CancellationToken cancellationToken = default)
    {
        PaymentResult result = await gateway.ChargeAsync(new Money(amount, currency), cardToken, cancellationToken);
        return result.Succeeded ? $"Paid: {result.TransactionId}" : $"Payment failed: {result.FailureReason}";
    }
}
