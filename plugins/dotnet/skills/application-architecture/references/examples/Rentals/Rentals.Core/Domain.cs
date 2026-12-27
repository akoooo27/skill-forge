namespace Rentals.Core;

public sealed record EquipmentUnit(string Id, string Name, decimal DailyRate, decimal DepositRate)
{
    public EquipmentUnit Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Equipment id and name are required.");
        if (DailyRate <= 0 || DepositRate is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(DailyRate), "Rate must be positive and deposit rate must be between zero and one.");
        return this;
    }
}

public sealed record RentalPeriod(DateOnly Start, DateOnly EndExclusive)
{
    public int Days
    {
        get
        {
            if (EndExclusive <= Start)
                throw new ArgumentException("Rental end must be after its start.");
            return EndExclusive.DayNumber - Start.DayNumber;
        }
    }

    public bool Overlaps(RentalPeriod other) => Start < other.EndExclusive && other.Start < EndExclusive;
}

public sealed record RentalPrice(decimal RentalCharge, decimal Deposit)
{
    public decimal TotalDue => RentalCharge + Deposit;

    public static RentalPrice For(EquipmentUnit unit, RentalPeriod period)
    {
        unit.Validate();
        var charge = decimal.Round(unit.DailyRate * period.Days, 2, MidpointRounding.AwayFromZero);
        var deposit = decimal.Ceiling(charge * unit.DepositRate * 100m) / 100m;
        return new RentalPrice(charge, deposit);
    }
}

public enum BookingStatus
{
    AwaitingPayment,
    Confirmed,
    PaymentDeclined,
    Cancelled
}

public sealed class RentalBooking
{
    private RentalBooking(Guid id, string requestId, EquipmentUnit unit, RentalPeriod period, RentalPrice price)
    {
        Id = id;
        RequestId = requestId;
        Unit = unit;
        Period = period;
        Price = price;
        Status = BookingStatus.AwaitingPayment;
    }

    public Guid Id { get; }
    public string RequestId { get; }
    public EquipmentUnit Unit { get; }
    public RentalPeriod Period { get; }
    public RentalPrice Price { get; }
    public BookingStatus Status { get; private set; }
    public string PaymentKey => $"rental:{Id:N}:deposit";

    public static RentalBooking Create(string requestId, EquipmentUnit unit, RentalPeriod period)
    {
        if (string.IsNullOrWhiteSpace(requestId))
            throw new ArgumentException("Request id is required.", nameof(requestId));
        unit.Validate();
        _ = period.Days;
        return new RentalBooking(Guid.NewGuid(), requestId, unit, period, RentalPrice.For(unit, period));
    }

    public bool Matches(EquipmentUnit unit, RentalPeriod period) => Unit == unit && Period == period;

    internal void ConfirmPayment()
    {
        if (Status == BookingStatus.Confirmed)
            return;
        if (Status != BookingStatus.AwaitingPayment)
            throw new InvalidOperationException($"Cannot confirm payment for {Status} booking.");
        Status = BookingStatus.Confirmed;
    }

    internal void DeclinePayment()
    {
        if (Status == BookingStatus.PaymentDeclined)
            return;
        if (Status != BookingStatus.AwaitingPayment)
            throw new InvalidOperationException($"Cannot decline payment for {Status} booking.");
        Status = BookingStatus.PaymentDeclined;
    }

    internal void Cancel(DateOnly today)
    {
        if (Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Only a confirmed booking can be cancelled.");
        if (Period.Start.DayNumber - today.DayNumber < 2)
            throw new InvalidOperationException("Cancellation requires at least two calendar days before rental start.");
        Status = BookingStatus.Cancelled;
    }
}
