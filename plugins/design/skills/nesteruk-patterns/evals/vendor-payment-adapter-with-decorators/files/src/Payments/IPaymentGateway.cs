namespace Payments;

public sealed record PaymentResult(bool Succeeded, string? TransactionId, string? FailureReason)
{
    public static PaymentResult Success(string transactionId) => new(true, transactionId, null);

    public static PaymentResult Failure(string reason) => new(false, null, reason);
}

/// <summary>The port our checkout depends on. Every payment provider must be usable through it.</summary>
public interface IPaymentGateway
{
    Task<PaymentResult> ChargeAsync(Money amount, string cardToken, CancellationToken cancellationToken = default);
}
