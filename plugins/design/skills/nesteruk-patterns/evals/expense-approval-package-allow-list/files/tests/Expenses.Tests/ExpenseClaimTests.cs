using Expenses;

namespace Expenses.Tests;

public class ExpenseClaimTests
{
    [Fact]
    public void New_claim_is_a_draft()
    {
        var claim = new ExpenseClaim("ana", 120m);
        Assert.Equal(ClaimStatus.Draft, claim.Status);
        Assert.Equal("ana", claim.SubmittedBy);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Amount_must_be_positive(decimal amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExpenseClaim("ana", amount));
    }

    [Fact]
    public void Submitter_is_required()
    {
        Assert.Throws<ArgumentException>(() => new ExpenseClaim(" ", 10m));
    }
}
