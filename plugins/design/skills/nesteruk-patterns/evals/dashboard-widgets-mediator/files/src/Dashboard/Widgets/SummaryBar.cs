using System.Globalization;

namespace Dashboard.Widgets;

/// <summary>One-line text summary at the bottom of the dashboard.</summary>
public sealed class SummaryBar
{
    public string Text { get; private set; } = string.Empty;

    public void Clear() => Text = string.Empty;

    public void ShowTotals(IReadOnlyList<Order> orders) =>
        Text = string.Create(CultureInfo.InvariantCulture, $"{orders.Count} orders, {orders.Sum(o => o.Amount):0.00} total");

    public void ShowOrder(Order order) =>
        Text = string.Create(CultureInfo.InvariantCulture, $"Order {order.Id}: {order.Amount:0.00} on {order.Day:yyyy-MM-dd} ({order.Region})");
}
