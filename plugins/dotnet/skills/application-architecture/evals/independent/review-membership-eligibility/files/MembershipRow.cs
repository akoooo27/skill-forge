// Membership private persistence model; status is Expired after the renewal date.
public sealed record MembershipRow(Guid CustomerId, string Status, DateOnly RenewalDate);
