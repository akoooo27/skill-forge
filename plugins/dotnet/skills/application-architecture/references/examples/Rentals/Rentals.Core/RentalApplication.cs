namespace Rentals.Core;

public sealed class RentalApplication(IRentalStore store, IPaymentGateway payments)
{
    public async Task<RentalBooking> BookAsync(string requestId, EquipmentUnit unit, RentalPeriod period, CancellationToken cancellationToken = default)
    {
        var booking = RentalBooking.Create(requestId, unit, period);
        var reservation = store.TryReserve(booking);
        if (!reservation.Reserved)
            throw new EquipmentUnavailableException(reservation.Conflict!);
        booking = reservation.Booking;

        if (booking.Status != BookingStatus.AwaitingPayment)
            return booking;

        await SettleDeposit(booking, cancellationToken);
        return booking;
    }

    public async Task<RentalBooking> RecoverPaymentAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        var booking = store.Find(bookingId) ?? throw new KeyNotFoundException($"Booking {bookingId} was not found.");
        if (booking.Status != BookingStatus.AwaitingPayment)
            return booking;

        var result = await payments.FindChargeAsync(booking.PaymentKey, cancellationToken);
        if (result is null)
            result = await payments.ChargeDepositAsync(booking.Id, booking.Price.Deposit, booking.PaymentKey, cancellationToken);
        ApplyPaymentResult(booking, result.Value);
        return booking;
    }

    public RentalBooking Cancel(Guid bookingId, DateOnly today)
    {
        store.Mutate(bookingId, booking => booking.Cancel(today));
        return store.Find(bookingId)!;
    }

    public IReadOnlyList<RentalBooking> Bookings() => store.GetAll();

    private async Task SettleDeposit(RentalBooking booking, CancellationToken cancellationToken)
    {
        try
        {
            var result = await payments.ChargeDepositAsync(booking.Id, booking.Price.Deposit, booking.PaymentKey, cancellationToken);
            ApplyPaymentResult(booking, result);
        }
        catch (PaymentUnavailableException)
        {
            // The external outcome is unknown. Keep the reservation and retry with the same key during recovery.
        }
    }

    private void ApplyPaymentResult(RentalBooking booking, PaymentResult result)
    {
        store.Mutate(booking.Id, current =>
        {
            // A competing recovery may have completed and been cancelled while we waited.
            if (current.Status != BookingStatus.AwaitingPayment)
                return;
            if (result == PaymentResult.Accepted)
                current.ConfirmPayment();
            else
                current.DeclinePayment();
        });
    }
}

public sealed class EquipmentUnavailableException(string message) : Exception(message);
