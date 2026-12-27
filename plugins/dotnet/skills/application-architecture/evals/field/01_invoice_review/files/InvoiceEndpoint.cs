public sealed class InvoiceEndpoint(InvoiceService service)
{
    public async Task<IResult> Pay(Guid id, CancellationToken ct)
    {
        var receipt = await service.Pay(id, ct);
        return receipt is null ? Results.NotFound() : Results.Ok(receipt);
    }
}
