using Dispatch;

public sealed class DeliveryTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private readonly Request order = new(Guid.NewGuid(), 7, "Bay 4");
    private Ledger Open() => new(Path.Combine(folder.FullName, "dispatch.json"));
    private SimulatedCourier Courier() => new(Path.Combine(folder.FullName, "courier.json"));
    public void Dispose() => folder.Delete(true);

    [Fact]
    public void Lost_reply_does_not_release_space_or_create_a_second_collection()
    {
        var ledger = Open();
        Assert.Equal(Decision.Accepted, ledger.Accept(order));
        var courier = new LostReply(Courier());
        Assert.Equal([order.Id], new Relay(ledger, courier).Flush());
        var restarted = Open();
        Assert.Null(restarted.Find(order.Id)!.Receipt);
        Assert.Equal(Decision.Duplicate, restarted.Accept(order));
        Assert.Equal(Decision.Full, restarted.Accept(order with { Id = Guid.NewGuid() }));
        Assert.Empty(new Relay(restarted, Courier()).Flush());
        Assert.NotNull(courier.Booked);
        Assert.Equal(courier.Booked, Open().Find(order.Id)!.Receipt);
        var unused = new LostReply(Courier());
        Assert.Empty(new Relay(Open(), unused).Flush());
        Assert.Null(unused.Booked);
    }

    [Fact]
    public void Invalid_and_conflicting_inputs_do_not_consume_quota()
    {
        var ledger = Open();
        Assert.Equal(Decision.Invalid, ledger.Accept(order with { Crates = -1 }));
        Assert.Equal(Decision.Accepted, ledger.Accept(order));
        Assert.Equal(Decision.Conflict, ledger.Accept(order with { Destination = "Bay 5" }));
        Assert.Equal(Decision.Accepted, ledger.Accept(order with { Id = Guid.NewGuid(), Crates = 5 }));
        Assert.Equal(Decision.Duplicate, ledger.Accept(order));
        Assert.Equal(order, Open().Find(order.Id)!.Request);
    }

    [Fact]
    public void Concurrent_requests_cannot_overbook()
    {
        var ledger = Open();
        var outcomes = Enumerable.Range(0, 8).AsParallel()
            .Select(_ => ledger.Accept(order with { Id = Guid.NewGuid() })).ToArray();
        Assert.Single(outcomes, d => d == Decision.Accepted);
        Assert.Equal(7, outcomes.Count(d => d == Decision.Full));
    }

    private sealed class LostReply(ICourier courier) : ICourier
    {
        public string? Booked { get; private set; }
        public string Book(Request request)
        {
            Booked = courier.Book(request);
            throw new TimeoutException();
        }
    }
}
