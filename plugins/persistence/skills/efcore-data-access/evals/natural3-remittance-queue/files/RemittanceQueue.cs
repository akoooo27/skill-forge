using Microsoft.EntityFrameworkCore;

namespace GreenwayAccounts.Queue;

public enum QueueState { AwaitingReview, Closed }
public enum PaymentState { Pending, Posted, Reversed }

public sealed class QueueEntry
{
    public long Id { get; set; }
    public QueueState State { get; set; }
    public int Priority { get; set; }
    public DateTime CreatedUtc { get; set; }
    public required string Reference { get; set; }
    public List<Payment> Payments { get; set; } = [];
    public List<ReviewNote> Notes { get; set; } = [];
}

public sealed class Payment
{
    public long Id { get; set; }
    public long EntryId { get; set; }
    public PaymentState State { get; set; }
    public decimal Amount { get; set; }
}

public sealed class ReviewNote
{
    public long Id { get; set; }
    public long EntryId { get; set; }
    public DateTime RecordedUtc { get; set; }
    public required string Text { get; set; }
}

public sealed record QueueRow(long Id, string Reference, int PostedCount,
    decimal PostedAmount, string? LatestNote);

public sealed class RemittanceQueue(FinanceDb db)
{
    public async Task<IReadOnlyList<QueueRow>> ListAsync(int offset, int limit, CancellationToken ct)
    {
        var entries = await db.QueueEntries.AsNoTracking()
            .Where(entry => entry.State == QueueState.AwaitingReview)
            .OrderByDescending(entry => entry.Priority)
            .ThenBy(entry => entry.CreatedUtc)
            .Skip(offset)
            .Take(limit)
            .Include(entry => entry.Payments)
            .Include(entry => entry.Notes)
            .ToListAsync(ct);

        return entries.Select(entry => new QueueRow(entry.Id, entry.Reference,
            entry.Payments.Count(payment => payment.State == PaymentState.Posted),
            entry.Payments.Where(payment => payment.State == PaymentState.Posted)
                .Sum(payment => payment.Amount),
            entry.Notes.OrderByDescending(note => note.RecordedUtc)
                .ThenByDescending(note => note.Id).FirstOrDefault()?.Text)).ToArray();
    }
}
