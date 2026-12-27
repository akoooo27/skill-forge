public sealed class Invoice
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Total { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public string? ChargeReference { get; private set; }
    public void MarkPaid(string reference, DateTimeOffset now)
    {
        if (PaidAt is not null) throw new InvalidOperationException("Already paid");
        PaidAt = now; ChargeReference = reference;
    }
}
