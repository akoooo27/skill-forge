namespace QuoteDesk.Domain;

public sealed class Quote
{
    private Quote(Guid id, decimal total, DateTimeOffset expiresAt)
    {
        Id = id;
        Total = total;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; }
    public decimal Total { get; }
    public DateTimeOffset ExpiresAt { get; }
    public QuoteStatus Status { get; private set; } = QuoteStatus.Pending;
    public string? ApprovedBy { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }

    public static Quote Create(Guid id, decimal total, DateTimeOffset expiresAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("Quote id is required.", nameof(id));
        if (total <= 0) throw new ArgumentOutOfRangeException(nameof(total), "Total must be positive.");
        return new Quote(id, total, expiresAt);
    }

    // The legacy import accepted every status and overwrote the approver.
    internal void Approve(string approver, DateTimeOffset now)
    {
        ApprovedBy = approver;
        Status = QuoteStatus.Approved;
    }
}
