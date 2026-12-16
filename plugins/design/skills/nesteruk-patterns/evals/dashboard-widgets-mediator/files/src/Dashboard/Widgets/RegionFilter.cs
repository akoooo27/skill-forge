namespace Dashboard.Widgets;

/// <summary>Drop-down that picks the region every other widget shows.</summary>
public sealed class RegionFilter
{
    public SalesChart? Chart { get; set; }

    public OrdersTable? Table { get; set; }

    public SummaryBar? Summary { get; set; }

    public string? SelectedRegion { get; private set; }

    public void Select(string? region)
    {
        SelectedRegion = region;
        Chart?.ShowRegion(region);
        Table?.ShowRegion(region);
        Summary?.Clear();
        Summary?.ShowTotals(Table?.VisibleOrders ?? Array.Empty<Order>());
    }
}
