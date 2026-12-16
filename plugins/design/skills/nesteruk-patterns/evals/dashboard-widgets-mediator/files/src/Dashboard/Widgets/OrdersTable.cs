namespace Dashboard.Widgets;

/// <summary>Grid of orders. Selecting a row highlights its day on the chart and shows it in the summary.</summary>
public sealed class OrdersTable
{
    private readonly IReadOnlyList<Order> _orders;
    private string? _region;
    private DateOnly? _day;

    public OrdersTable(IReadOnlyList<Order> orders) => _orders = orders;

    public SalesChart? Chart { get; set; }

    public SummaryBar? Summary { get; set; }

    public IReadOnlyList<Order> VisibleOrders =>
        _orders.Where(o => (_region is null || o.Region == _region) && (_day is null || o.Day == _day)).ToList();

    public Order? SelectedOrder { get; private set; }

    public void ShowRegion(string? region)
    {
        _region = region;
        _day = null;
        SelectedOrder = null;
    }

    public void ShowDay(DateOnly day)
    {
        _day = day;
        SelectedOrder = null;
    }

    public void SelectOrder(int id)
    {
        SelectedOrder = VisibleOrders.Single(o => o.Id == id);
        Chart?.Highlight(SelectedOrder.Day);
        Summary?.ShowOrder(SelectedOrder);
    }
}
