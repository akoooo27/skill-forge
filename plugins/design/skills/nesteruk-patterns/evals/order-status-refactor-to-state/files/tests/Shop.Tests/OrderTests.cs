using Shop;

namespace Shop.Tests;

public class OrderTests
{
    [Fact]
    public void A_new_order_can_be_paid_shipped_and_delivered()
    {
        var order = NewOrder(50m);

        order.Pay(50m);
        order.Ship("TRK-1");
        order.MarkDelivered();

        Assert.Equal(OrderStatus.Delivered, order.Status);
        Assert.Equal("TRK-1", order.TrackingNumber);
        Assert.Equal(new[] { "Created", "Paid 50", "Shipped TRK-1", "Delivered" }, order.History);
    }

    [Fact]
    public void Paying_the_wrong_amount_is_rejected()
    {
        var order = NewOrder(50m);

        Assert.Throws<InvalidOperationException>(() => order.Pay(49m));
        Assert.Equal(OrderStatus.New, order.Status);
    }

    [Fact]
    public void An_unpaid_order_cannot_be_shipped()
    {
        var order = NewOrder(50m);

        Assert.Throws<InvalidOperationException>(() => order.Ship("TRK-1"));
    }

    [Fact]
    public void Cancelling_a_paid_order_refunds_the_total()
    {
        var order = NewOrder(50m);
        order.Pay(50m);

        order.Cancel("customer request");

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(50m, order.RefundedAmount);
    }

    [Fact]
    public void A_shipped_order_cannot_be_cancelled()
    {
        var order = NewOrder(50m);
        order.Pay(50m);
        order.Ship("TRK-1");

        Assert.False(order.CanCancel);
        Assert.Throws<InvalidOperationException>(() => order.Cancel("too late"));
    }

    [Fact]
    public void Delivery_reported_twice_is_ignored()
    {
        var order = NewOrder(50m);
        order.Pay(50m);
        order.Ship("TRK-1");
        order.MarkDelivered();

        order.MarkDelivered();

        Assert.Equal(4, order.History.Count);
    }

    private static Order NewOrder(decimal total) => new(Guid.NewGuid(), total);
}
