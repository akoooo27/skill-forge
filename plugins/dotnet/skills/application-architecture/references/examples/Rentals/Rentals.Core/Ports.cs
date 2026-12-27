namespace Rentals.Core;

public interface IRentalStore
{
    ReservationResult TryReserve(RentalBooking booking);
    RentalBooking? Find(Guid bookingId);
    RentalBooking? FindByRequestId(string requestId);
    IReadOnlyList<RentalBooking> GetAll();
    void Mutate(Guid bookingId, Action<RentalBooking> change);
}

public sealed record ReservationResult(bool Reserved, RentalBooking Booking, string? Conflict, bool IsReplay = false)
{
    public static ReservationResult Success(RentalBooking booking) => new(true, booking, null);
    public static ReservationResult Replay(RentalBooking booking) => new(true, booking, null, true);
    public static ReservationResult Rejected(RentalBooking attempted, string reason) => new(false, attempted, reason);
}

public enum PaymentResult
{
    Accepted,
    Declined
}

public interface IPaymentGateway
{
    Task<PaymentResult> ChargeDepositAsync(Guid bookingId, decimal amount, string idempotencyKey, CancellationToken cancellationToken);
    Task<PaymentResult?> FindChargeAsync(string idempotencyKey, CancellationToken cancellationToken);
}

public sealed class PaymentUnavailableException(string message) : Exception(message);

public sealed class IdempotencyConflictException(string message) : Exception(message);
