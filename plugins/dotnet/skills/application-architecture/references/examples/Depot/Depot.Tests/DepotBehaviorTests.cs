using Depot.Features.FulfillOrder;
using Depot.Features.ReceiveStock;
using Depot.Features.RegisterItem;
using Depot.Inventory;

namespace Depot.Tests;

public sealed class DepotBehaviorTests
{
    public static IEnumerable<object[]> Stages()
    {
        yield return ["legacy monolith", (Func<IDepotScenario>)(() => new LegacyMonolithFixture())];
        yield return ["bridge service", (Func<IDepotScenario>)(() => new BridgeFixture())];
        yield return ["vertical slices", (Func<IDepotScenario>)(() => new VerticalSliceScenario())];
    }

    [Theory]
    [MemberData(nameof(Stages))]
    public void Register_receive_and_fulfill_succeeds(string _, Func<IDepotScenario> create)
    {
        var scenario = create();

        Assert.Equal("item-registered", scenario.Register("A-100").Code);
        Assert.Equal("stock-received", scenario.Receive("A-100", 8).Code);
        Assert.Equal("order-fulfilled", scenario.Fulfill("O-7", [new("A-100", 3)]).Code);
        Assert.Equal(5, scenario.Stock("A-100"));
    }

    [Theory]
    [MemberData(nameof(Stages))]
    public void Rejections_leave_stock_unchanged(string _, Func<IDepotScenario> create)
    {
        var scenario = create();
        scenario.Register("A-100");
        scenario.Receive("A-100", 4);

        Assert.Equal("invalid-sku", scenario.Register(" ").Code);
        Assert.Equal("item-already-exists", scenario.Register("a-100").Code);
        Assert.Equal("invalid-quantity", scenario.Receive("A-100", 0).Code);
        Assert.Equal("unknown-item", scenario.Receive("MISSING", 1).Code);
        Assert.Equal("insufficient-stock", scenario.Fulfill("O-8", [new("A-100", 5)]).Code);
        Assert.Equal(4, scenario.Stock("A-100"));
    }

    [Theory]
    [MemberData(nameof(Stages))]
    public void Fulfill_order_validates_all_lines_before_changing_any_stock(string _, Func<IDepotScenario> create)
    {
        var scenario = create();
        scenario.Register("A-100");
        scenario.Register("B-200");
        scenario.Receive("A-100", 5);
        scenario.Receive("B-200", 2);

        Assert.Equal("insufficient-stock", scenario.Fulfill("O-9", [new("A-100", 3), new("B-200", 3)]).Code);
        Assert.Equal(5, scenario.Stock("A-100"));
        Assert.Equal(2, scenario.Stock("B-200"));
    }

    [Theory]
    [MemberData(nameof(Stages))]
    public void Shared_invariant_prevents_negative_stock_and_duplicate_fulfillment(string _, Func<IDepotScenario> create)
    {
        var scenario = create();
        scenario.Register("A-100");
        scenario.Receive("A-100", 2);

        Assert.Equal("order-fulfilled", scenario.Fulfill("O-10", [new("A-100", 2)]).Code);
        Assert.Equal("order-already-fulfilled", scenario.Fulfill("O-10", [new("A-100", 1)]).Code);
        Assert.Equal("insufficient-stock", scenario.Fulfill("O-11", [new("A-100", 1)]).Code);
        Assert.Equal("order-already-fulfilled", scenario.Fulfill("O-10", [new("A-100", 1), new("A-100", 2)]).Code);
        Assert.Equal("duplicate-item-line", scenario.Fulfill("O-12", [new("A-100", 1), new("a-100", 2)]).Code);
        Assert.Equal(0, scenario.Stock("A-100"));
    }

    [Fact]
    public void State_itself_rejects_invalid_writes_from_other_callers()
    {
        var state = new DepotState();
        Assert.True(state.TryCreateItem("A"));
        Assert.True(state.TryReceive("A", 5));
        Assert.False(state.TryReceive("A", -10));
        Assert.Equal(FulfillmentCommit.DuplicateItem,
            state.TryCommitFulfillment("O", [new("A", 4), new("a", 4)]));
        Assert.Equal(FulfillmentCommit.InvalidLines, state.TryCommitFulfillment("O", [new("A", -4)]));
        Assert.Equal(5, state.AvailableStock("A"));
    }

    public interface IDepotScenario
    {
        OperationResult Register(string sku);

        OperationResult Receive(string sku, int quantity);

        OperationResult Fulfill(string orderId, IReadOnlyList<OrderLine> lines);

        int? Stock(string sku);
    }

    private sealed class VerticalSliceScenario : IDepotScenario
    {
        private readonly DepotState _state = new();
        private readonly RegisterItemHandler _register;
        private readonly ReceiveStockHandler _receive;
        private readonly FulfillOrderHandler _fulfill;

        public VerticalSliceScenario()
        {
            _register = new RegisterItemHandler(_state);
            _receive = new ReceiveStockHandler(_state);
            _fulfill = new FulfillOrderHandler(_state);
        }

        public OperationResult Register(string sku) => _register.Handle(sku);

        public OperationResult Receive(string sku, int quantity) => _receive.Handle(sku, quantity);

        public OperationResult Fulfill(string orderId, IReadOnlyList<OrderLine> lines) => _fulfill.Handle(orderId, lines);

        public int? Stock(string sku) => _state.AvailableStock(sku);
    }
}
