namespace Shop;

public sealed class Order
{
    private readonly List<string> _history = new();

    public Order(Guid id, decimal total)
    {
        Id = id;
        Total = total;
        Status = OrderStatus.New;
        _history.Add("Created");
    }

    public Guid Id { get; }

    public decimal Total { get; }

    public OrderStatus Status { get; private set; }

    public string? TrackingNumber { get; private set; }

    public decimal RefundedAmount { get; private set; }

    public IReadOnlyList<string> History => _history;

    public bool CanCancel
    {
        get
        {
            switch (Status)
            {
                case OrderStatus.New:
                case OrderStatus.Paid:
                    return true;
                default:
                    return false;
            }
        }
    }

    public void Pay(decimal amount)
    {
        switch (Status)
        {
            case OrderStatus.New:
                if (amount != Total)
                {
                    throw new InvalidOperationException($"Payment of {amount} does not match order total {Total}.");
                }

                Status = OrderStatus.Paid;
                _history.Add($"Paid {amount}");
                break;
            case OrderStatus.Paid:
            case OrderStatus.Shipped:
            case OrderStatus.Delivered:
                throw new InvalidOperationException("Order is already paid.");
            case OrderStatus.Cancelled:
                throw new InvalidOperationException("Cannot pay a cancelled order.");
            default:
                throw new InvalidOperationException($"Unknown status {Status}.");
        }
    }

    public void Ship(string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            throw new ArgumentException("Tracking number is required.", nameof(trackingNumber));
        }

        switch (Status)
        {
            case OrderStatus.Paid:
                TrackingNumber = trackingNumber;
                Status = OrderStatus.Shipped;
                _history.Add($"Shipped {trackingNumber}");
                break;
            case OrderStatus.New:
                throw new InvalidOperationException("Cannot ship an unpaid order.");
            case OrderStatus.Shipped:
            case OrderStatus.Delivered:
                throw new InvalidOperationException("Order is already shipped.");
            case OrderStatus.Cancelled:
                throw new InvalidOperationException("Cannot ship a cancelled order.");
            default:
                throw new InvalidOperationException($"Unknown status {Status}.");
        }
    }

    public void MarkDelivered()
    {
        switch (Status)
        {
            case OrderStatus.Shipped:
                Status = OrderStatus.Delivered;
                _history.Add("Delivered");
                break;
            case OrderStatus.Delivered:
                break; // idempotent: couriers sometimes report twice
            default:
                throw new InvalidOperationException($"Cannot deliver an order that is {Status}.");
        }
    }

    public void Cancel(string reason)
    {
        switch (Status)
        {
            case OrderStatus.New:
                Status = OrderStatus.Cancelled;
                _history.Add($"Cancelled: {reason}");
                break;
            case OrderStatus.Paid:
                RefundedAmount = Total;
                Status = OrderStatus.Cancelled;
                _history.Add($"Cancelled: {reason}; refunded {Total}");
                break;
            case OrderStatus.Cancelled:
                break; // already cancelled
            default:
                throw new InvalidOperationException($"Cannot cancel an order that is {Status}.");
        }
    }
}
