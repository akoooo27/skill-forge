using Rentals.Core;
using Rentals.Host;

namespace Rentals.Tests;

public sealed class RentalTests
{
    private static readonly EquipmentUnit Camera = new("camera-1", "Cinema camera", 120m, 0.25m);

    [Fact]
    public void Calculates_period_price_and_rounded_deposit()
    {
        var price = RentalPrice.For(Camera, new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13)));

        Assert.Equal(360m, price.RentalCharge);
        Assert.Equal(90m, price.Deposit);
        Assert.Equal(450m, price.TotalDue);
        var oneDay = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 11));
        Assert.Equal(0.26m, RentalPrice.For(Camera with { DailyRate = 1.01m }, oneDay).Deposit);
    }

    [Fact]
    public void Rental_periods_are_start_inclusive_and_end_exclusive()
    {
        var first = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));
        var nextDay = new RentalPeriod(new DateOnly(2027, 4, 13), new DateOnly(2027, 4, 15));
        var overlapping = new RentalPeriod(new DateOnly(2027, 4, 12), new DateOnly(2027, 4, 15));

        Assert.False(first.Overlaps(nextDay));
        Assert.True(first.Overlaps(overlapping));
    }

    [Fact]
    public async Task Atomically_allocates_unit_when_two_overlapping_requests_race()
    {
        var (application, _, _) = NewApplication();
        using var barrier = new Barrier(2);
        var period = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));
        var requests = new[] { "race-a", "race-b" };

        var results = await Task.WhenAll(requests.Select(request => Task.Run(async () =>
        {
            barrier.SignalAndWait();
            try
            {
                return await application.BookAsync(request, Camera, period);
            }
            catch (EquipmentUnavailableException)
            {
                return null;
            }
        })));

        Assert.Single(results, result => result is not null);
        Assert.Single(results, result => result is null);
    }

    [Fact]
    public async Task Same_request_id_returns_same_booking_and_charges_once()
    {
        var (application, _, payments) = NewApplication();
        var period = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));

        var first = await application.BookAsync("same-request", Camera, period);
        var duplicate = await application.BookAsync("same-request", Camera, period);

        Assert.Equal(first.Id, duplicate.Id);
        Assert.Equal(BookingStatus.Confirmed, duplicate.Status);
        Assert.Equal(1, payments.ChargeEffects);
    }

    [Fact]
    public async Task Request_id_cannot_be_reused_for_different_rental()
    {
        var (application, _, _) = NewApplication();
        var period = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));
        await application.BookAsync("same-request", Camera, period);

        await Assert.ThrowsAsync<IdempotencyConflictException>(() =>
            application.BookAsync("same-request", Camera with { DailyRate = 1m }, period));
        await Assert.ThrowsAsync<IdempotencyConflictException>(() =>
            application.BookAsync("same-request", Camera, new RentalPeriod(new DateOnly(2027, 4, 11), new DateOnly(2027, 4, 14))));
    }

    [Fact]
    public async Task Recovers_ambiguous_payment_without_charging_twice()
    {
        var (application, _, payments) = NewApplication();
        payments.QueueBehavior(PaymentBehavior.AcceptThenLoseReply);
        var period = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));

        var pending = await application.BookAsync("uncertain-payment", Camera, period);
        Assert.Equal(BookingStatus.AwaitingPayment, pending.Status);
        Assert.Equal(1, payments.ChargeEffects);

        await Assert.ThrowsAsync<EquipmentUnavailableException>(() =>
            application.BookAsync("other", Camera, period));
        var recovered = await application.RecoverPaymentAsync(pending.Id);

        Assert.Equal(BookingStatus.Confirmed, recovered.Status);
        Assert.Equal(1, payments.ChargeEffects);
        Assert.Equal(1, payments.ChargeAttempts);
    }

    [Fact]
    public async Task Declined_payment_releases_equipment_but_same_request_remains_idempotent()
    {
        var (application, _, payments) = NewApplication();
        payments.QueueBehavior(PaymentBehavior.Decline);
        var period = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));

        var declined = await application.BookAsync("declined-request", Camera, period);
        var replay = await application.BookAsync("declined-request", Camera, period);
        var next = await application.BookAsync("new-request", Camera, period);

        Assert.Equal(BookingStatus.PaymentDeclined, declined.Status);
        Assert.Equal(declined.Id, replay.Id);
        Assert.Equal(BookingStatus.Confirmed, next.Status);
        Assert.Equal(2, payments.ChargeEffects);
    }

    [Fact]
    public async Task Cancellation_requires_two_calendar_days_and_releases_allocation()
    {
        var (application, _, _) = NewApplication();
        var period = new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13));
        var booking = await application.BookAsync("cancel-me", Camera, period);

        Assert.Throws<InvalidOperationException>(() => application.Cancel(booking.Id, new DateOnly(2027, 4, 9)));
        var cancelled = application.Cancel(booking.Id, new DateOnly(2027, 4, 8));
        var replacement = await application.BookAsync("replacement", Camera, period);

        Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
        Assert.Equal(BookingStatus.Confirmed, replacement.Status);
    }

    private static (RentalApplication Application, InMemoryRentalStore Store, SimulatedPaymentGateway Payments) NewApplication()
    {
        var store = new InMemoryRentalStore([Camera]);
        var payments = new SimulatedPaymentGateway();
        return (new RentalApplication(store, payments), store, payments);
    }
}
