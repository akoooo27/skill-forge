namespace AcmePay.Sdk;

/// <summary>Vendor SDK client. Do not modify (see README.md in this folder).</summary>
public sealed class AcmePayClient
{
    private readonly IAcmeTransport _transport;

    public AcmePayClient(IAcmeTransport transport) => _transport = transport;

    /// <summary>Charges a card. Amount is in minor units (cents). Throws <see cref="AcmeTransientException"/> on timeouts and 5xx.</summary>
    public AcmeChargeResponse Charge(long amountInMinorUnits, string iso4217Currency, string cardToken) =>
        _transport.Send(new AcmeChargeRequest(amountInMinorUnits, iso4217Currency.ToUpperInvariant(), cardToken));
}

public interface IAcmeTransport
{
    AcmeChargeResponse Send(AcmeChargeRequest request);
}

public sealed record AcmeChargeRequest(long AmountInMinorUnits, string Currency, string CardToken);

public sealed record AcmeChargeResponse(string Status, string? TransactionId, string? DeclineReason)
{
    public const string Approved = "APPROVED";
    public const string Declined = "DECLINED";
}

public sealed class AcmeTransientException(string message) : Exception(message);
