namespace Dashboard.Widgets;

/// <summary>Daily sales chart. Clicking a day narrows the table to that day.</summary>
public sealed class SalesChart
{
    private readonly IReadOnlyList<Order> _orders;

    public SalesChart(IReadOnlyList<Order> orders) => _orders = orders;

    public OrdersTable? Table { get; set; }

    public SummaryBar? Summary { get; set; }

    public string? Region { get; private set; }

    public DateOnly? HighlightedDay { get; private set; }

    public IReadOnlyDictionary<DateOnly, decimal> Points =>
        _orders.Where(o => Region is null || o.Region == Region)
            .GroupBy(o => o.Day)
            .ToDictionary(g => g.Key, g => g.Sum(o => o.Amount));

    public void ShowRegion(string? region)
    {
        Region = region;
        HighlightedDay = null;
    }

    public void Highlight(DateOnly day) => HighlightedDay = day;

    public void ClickDay(DateOnly day)
    {
        HighlightedDay = day;
        Table?.ShowDay(day);
        Summary?.ShowTotals(Table?.VisibleOrders ?? Array.Empty<Order>());
    }
}
