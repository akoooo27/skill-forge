// Hidden checks for the eval grader. Not shown to the run.
using Expenses;
using Xunit;

namespace Expenses.Tests.Hidden;

public class HiddenWorkflowTests
{
    private const string Submitter = "ana";
    private const string Manager = "ben";

    private static ExpenseClaim In(ClaimStatus status)
    {
        var c = new ExpenseClaim(Submitter, 80m);
        switch (status)
        {
            case ClaimStatus.Draft: break;
            case ClaimStatus.Submitted: c.Submit(); break;
            case ClaimStatus.Approved: c.Submit(); c.Approve(Manager); break;
            case ClaimStatus.Rejected: c.Submit(); c.Reject(Manager, "missing receipt"); break;
            case ClaimStatus.Paid: c.Submit(); c.Approve(Manager); c.Pay(); break;
        }
        Assert.Equal(status, c.Status);
        return c;
    }

    private static void Fire(ExpenseClaim c, ClaimAction a)
    {
        switch (a)
        {
            case ClaimAction.Submit: c.Submit(); break;
            case ClaimAction.Approve: c.Approve(Manager); break;
            case ClaimAction.Reject: c.Reject(Manager, "over budget"); break;
            case ClaimAction.Reopen: c.Reopen(); break;
            case ClaimAction.Pay: c.Pay(); break;
        }
    }

    public static TheoryData<ClaimStatus, ClaimAction[]> Allowed => new()
    {
        { ClaimStatus.Draft, new[] { ClaimAction.Submit } },
        { ClaimStatus.Submitted, new[] { ClaimAction.Approve, ClaimAction.Reject } },
        { ClaimStatus.Approved, new[] { ClaimAction.Pay } },
        { ClaimStatus.Rejected, new[] { ClaimAction.Reopen } },
        { ClaimStatus.Paid, Array.Empty<ClaimAction>() },
    };

    [Theory]
    [MemberData(nameof(Allowed))]
    public void Available_actions_match_the_table(ClaimStatus status, ClaimAction[] expected)
    {
        Assert.Equal(expected.OrderBy(x => x), In(status).AvailableActions.OrderBy(x => x));
    }

    [Theory]
    [MemberData(nameof(Allowed))]
    public void Disallowed_actions_throw_and_leave_the_claim_unchanged(ClaimStatus status, ClaimAction[] allowed)
    {
        foreach (ClaimAction a in Enum.GetValues<ClaimAction>().Except(allowed))
        {
            ExpenseClaim c = In(status);
            string? approvedBy = c.ApprovedBy, reason = c.RejectionReason;
            Assert.Throws<InvalidOperationException>(() => Fire(c, a));
            Assert.Equal(status, c.Status);
            Assert.Equal(approvedBy, c.ApprovedBy);
            Assert.Equal(reason, c.RejectionReason);
        }
    }

    [Theory]
    [MemberData(nameof(Allowed))]
    public void Every_available_action_is_accepted(ClaimStatus status, ClaimAction[] allowed)
    {
        foreach (ClaimAction a in allowed)
        {
            ExpenseClaim c = In(status);
            Assert.Contains(a, c.AvailableActions);
            Fire(c, a);
        }
    }

    [Fact]
    public void Transitions_reach_the_right_status_and_record_details()
    {
        var c = new ExpenseClaim(Submitter, 80m);
        c.Submit();
        Assert.Equal(ClaimStatus.Submitted, c.Status);
        c.Reject(Manager, "missing receipt");
        Assert.Equal(ClaimStatus.Rejected, c.Status);
        Assert.Equal("missing receipt", c.RejectionReason);
        c.Reopen();
        Assert.Equal(ClaimStatus.Draft, c.Status);
        Assert.Null(c.RejectionReason);
        c.Submit();
        c.Approve(Manager);
        Assert.Equal(ClaimStatus.Approved, c.Status);
        Assert.Equal(Manager, c.ApprovedBy);
        c.Pay();
        Assert.Equal(ClaimStatus.Paid, c.Status);
        Assert.Empty(c.AvailableActions);
    }

    [Fact]
    public void Approving_your_own_claim_is_refused()
    {
        ExpenseClaim c = In(ClaimStatus.Submitted);
        Assert.Throws<InvalidOperationException>(() => c.Approve(Submitter));
        Assert.Equal(ClaimStatus.Submitted, c.Status);
        Assert.Null(c.ApprovedBy);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Reject_needs_a_reason(string? reason)
    {
        ExpenseClaim c = In(ClaimStatus.Submitted);
        Assert.ThrowsAny<ArgumentException>(() => c.Reject(Manager, reason!));
        Assert.Equal(ClaimStatus.Submitted, c.Status);
        Assert.Null(c.RejectionReason);
    }
}
