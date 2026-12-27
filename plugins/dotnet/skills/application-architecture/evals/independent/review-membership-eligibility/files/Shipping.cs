public sealed class ShippingQuote(IMembershipReadStore members, ICarrierCoverage coverage)
{
    public async Task<Quote> Create(Guid customerId, Address address, CancellationToken ct)
    {
        var row = await members.Find(customerId, ct);
        var memberRate = row is { Status: "Active" };
        var serviceable = await coverage.IsServiceable(address, ct);
        return new Quote(serviceable, memberRate ? 0m : 7.50m);
    }
}
