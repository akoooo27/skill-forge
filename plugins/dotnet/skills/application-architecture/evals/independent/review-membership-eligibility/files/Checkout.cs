public sealed class Checkout(IShippingQuote shipping)
{
    // Checkout receives a quote; it does not read membership data.
    public Task<Quote> Quote(Guid customerId, Address address, CancellationToken ct) => shipping.Create(customerId, address, ct);
}
