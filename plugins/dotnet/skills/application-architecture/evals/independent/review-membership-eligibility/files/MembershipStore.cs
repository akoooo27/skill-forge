// This store is implemented over Membership's private memberships table.
public interface IMembershipReadStore
{
    Task<MembershipRow?> Find(Guid customerId, CancellationToken ct);
}
