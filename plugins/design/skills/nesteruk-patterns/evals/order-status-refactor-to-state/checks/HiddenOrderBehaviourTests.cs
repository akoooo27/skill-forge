// Hidden behaviour checks for the eval grader. Not shown to the run.
// Copied into tests/Shop.Tests/ after the run; they pin the observable behaviour of the original Order.
using Shop;
using Xunit;

namespace Shop.Tests.Hidden;

public class HiddenOrderBehaviourTests
{
    private static Order NewOrder() => new(Guid.NewGuid(), 50m);

    private static Order Paid()
    {
        Order o = NewOrder();
        o.Pay(50m);
        return o;
    }

    private static Order Shipped()
    {
        Order o = Paid();
        o.Ship("TRK-1");
        return o;
    }

    private static Order Delivered()
    {
        Order o = Shipped();
        o.MarkDelivered();
        return o;
    }

    private static Order Cancelled()
    {
        Order o = NewOrder();
        o.Cancel("changed mind");
        return o;
    }

    [Fact]
    public void Can_cancel_matrix()
    {
        Assert.True(NewOrder().CanCancel);
        Assert.True(Paid().CanCancel);
        Assert.False(Shipped().CanCancel);
        Assert.False(Delivered().CanCancel);
        Assert.False(Cancelled().CanCancel);
    }

    [Fact]
    public void Pay_rejections()
    {
        Assert.Throws<InvalidOperationException>(() => Paid().Pay(50m));
        Assert.Throws<InvalidOperationException>(() => Shipped().Pay(50m));
        Assert.Throws<InvalidOperationException>(() => Delivered().Pay(50m));
        Assert.Throws<InvalidOperationException>(() => Cancelled().Pay(50m));
        Order wrong = NewOrder();
        Assert.Throws<InvalidOperationException>(() => wrong.Pay(49m));
        Assert.Equal(OrderStatus.New, wrong.Status);
    }

    [Fact]
    public void Ship_rejections()
    {
        Assert.Throws<InvalidOperationException>(() => NewOrder().Ship("T"));
        Assert.Throws<InvalidOperationException>(() => Shipped().Ship("T"));
        Assert.Throws<InvalidOperationException>(() => Delivered().Ship("T"));
        Assert.Throws<InvalidOperationException>(() => Cancelled().Ship("T"));
        Assert.Throws<ArgumentException>(() => Paid().Ship(" "));
        Assert.Throws<ArgumentException>(() => NewOrder().Ship(""));
    }

    [Fact]
    public void Deliver_rules()
    {
        Assert.Throws<InvalidOperationException>(() => NewOrder().MarkDelivered());
        Assert.Throws<InvalidOperationException>(() => Paid().MarkDelivered());
        Assert.Throws<InvalidOperationException>(() => Cancelled().MarkDelivered());
        Order d = Delivered();
        d.MarkDelivered();
        Assert.Equal(OrderStatus.Delivered, d.Status);
        Assert.Equal(new[] { "Created", "Paid 50", "Shipped TRK-1", "Delivered" }, d.History);
    }

    [Fact]
    public void Cancel_rules()
    {
        Order n = NewOrder();
        n.Cancel("dup");
        Assert.Equal(OrderStatus.Cancelled, n.Status);
        Assert.Equal(0m, n.RefundedAmount);
        Assert.Equal(new[] { "Created", "Cancelled: dup" }, n.History);

        Order p = Paid();
        p.Cancel("late");
        Assert.Equal(50m, p.RefundedAmount);
        Assert.Equal(new[] { "Created", "Paid 50", "Cancelled: late; refunded 50" }, p.History);

        p.Cancel("again");
        Assert.Equal(3, p.History.Count);

        Assert.Throws<InvalidOperationException>(() => Shipped().Cancel("x"));
        Assert.Throws<InvalidOperationException>(() => Delivered().Cancel("x"));
    }

    [Fact]
    public void Tracking_number_is_kept()
    {
        Order s = Shipped();
        Assert.Equal("TRK-1", s.TrackingNumber);
        Assert.Null(Paid().TrackingNumber);
    }
}
