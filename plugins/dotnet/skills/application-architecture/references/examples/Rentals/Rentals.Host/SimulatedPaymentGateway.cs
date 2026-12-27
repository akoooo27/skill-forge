using Rentals.Core;

namespace Rentals.Host;

public enum PaymentBehavior
{
    Accept,
    Decline,
    AcceptThenLoseReply
}

public sealed class SimulatedPaymentGateway : IPaymentGateway
{
    private readonly object _gate = new();
    private readonly Queue<PaymentBehavior> _behaviors = new();
    private readonly Dictionary<string, PaymentResult> _charges = new(StringComparer.Ordinal);
    private int _chargeEffects;
    private int _chargeAttempts;

    public int ChargeEffects
    {
        get { lock (_gate) return _chargeEffects; }
    }

    public int ChargeAttempts
    {
        get { lock (_gate) return _chargeAttempts; }
    }

    public void QueueBehavior(PaymentBehavior behavior)
    {
        lock (_gate)
            _behaviors.Enqueue(behavior);
    }

    public Task<PaymentResult> ChargeDepositAsync(Guid bookingId, decimal amount, string idempotencyKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            _chargeAttempts++;
            if (_charges.TryGetValue(idempotencyKey, out var prior))
                return Task.FromResult(prior);

            var behavior = _behaviors.Count == 0 ? PaymentBehavior.Accept : _behaviors.Dequeue();
            var result = behavior == PaymentBehavior.Decline ? PaymentResult.Declined : PaymentResult.Accepted;
            _charges.Add(idempotencyKey, result);
            _chargeEffects++;
            if (behavior == PaymentBehavior.AcceptThenLoseReply)
                throw new PaymentUnavailableException("The payment was processed but its reply was lost.");
            return Task.FromResult(result);
        }
    }

    public Task<PaymentResult?> FindChargeAsync(string idempotencyKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
            return Task.FromResult(_charges.TryGetValue(idempotencyKey, out var result) ? (PaymentResult?)result : null);
    }
}
