namespace Expenses;

public sealed class ExpenseClaim
{
    public ExpenseClaim(string submittedBy, decimal amount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(submittedBy);
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "An expense claim must be for a positive amount.");
        }

        SubmittedBy = submittedBy;
        Amount = amount;
    }

    public string SubmittedBy { get; }

    public decimal Amount { get; }

    public ClaimStatus Status { get; private set; } = ClaimStatus.Draft;

    public string? ApprovedBy { get; private set; }

    public string? RejectionReason { get; private set; }

    /// <summary>The actions allowed in the current status. The UI uses this to enable buttons.</summary>
    public IReadOnlyCollection<ClaimAction> AvailableActions => throw new NotImplementedException("EXP-41");

    public void Submit() => throw new NotImplementedException("EXP-41");

    public void Approve(string approver) => throw new NotImplementedException("EXP-41");

    public void Reject(string approver, string reason) => throw new NotImplementedException("EXP-41");

    public void Reopen() => throw new NotImplementedException("EXP-41");

    public void Pay() => throw new NotImplementedException("EXP-41");
}
