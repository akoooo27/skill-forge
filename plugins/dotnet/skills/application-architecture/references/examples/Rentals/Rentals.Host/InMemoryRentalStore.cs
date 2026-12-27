using Rentals.Core;

namespace Rentals.Host;

public sealed class InMemoryRentalStore(IEnumerable<EquipmentUnit> units) : IRentalStore
{
    private readonly object _gate = new();
    private readonly Dictionary<string, EquipmentUnit> _units = units.ToDictionary(unit => unit.Id, StringComparer.Ordinal);
    private readonly Dictionary<Guid, RentalBooking> _bookings = [];
    private readonly Dictionary<string, RentalBooking> _requests = new(StringComparer.Ordinal);

    public ReservationResult TryReserve(RentalBooking booking)
    {
        lock (_gate)
        {
            if (_requests.TryGetValue(booking.RequestId, out var replay))
            {
                if (!replay.Matches(booking.Unit, booking.Period))
                    throw new IdempotencyConflictException("Request id was already used for a different rental.");
                return ReservationResult.Replay(replay);
            }

            if (!_units.TryGetValue(booking.Unit.Id, out var catalogUnit) || catalogUnit != booking.Unit)
                throw new ArgumentException("The requested equipment is not in the catalog.");

            var conflict = _bookings.Values.FirstOrDefault(existing =>
                existing.Unit.Id == booking.Unit.Id &&
                existing.Period.Overlaps(booking.Period) &&
                existing.Status is BookingStatus.AwaitingPayment or BookingStatus.Confirmed);
            if (conflict is not null)
                return ReservationResult.Rejected(booking, $"Equipment {booking.Unit.Name} is unavailable for the requested period.");

            _bookings.Add(booking.Id, booking);
            _requests.Add(booking.RequestId, booking);
            return ReservationResult.Success(booking);
        }
    }

    public RentalBooking? Find(Guid bookingId)
    {
        lock (_gate)
            return _bookings.GetValueOrDefault(bookingId);
    }

    public RentalBooking? FindByRequestId(string requestId)
    {
        lock (_gate)
            return _requests.GetValueOrDefault(requestId);
    }

    public IReadOnlyList<RentalBooking> GetAll()
    {
        lock (_gate)
            return _bookings.Values.ToArray();
    }

    public void Mutate(Guid bookingId, Action<RentalBooking> change)
    {
        lock (_gate)
        {
            if (!_bookings.TryGetValue(bookingId, out var booking))
                throw new KeyNotFoundException($"Booking {bookingId} was not found.");
            change(booking);
        }
    }
}
