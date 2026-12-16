// Hidden checks for the eval grader. Not shown to the run.
using Dashboard;
using Xunit;

namespace Dashboard.Tests.Hidden;

public class HiddenInteractionTests
{
    private static readonly Order[] Orders =
    {
        new(1, "North", new DateOnly(2026, 12, 1), 100m),
        new(2, "North", new DateOnly(2026, 12, 2), 50m),
        new(3, "South", new DateOnly(2026, 12, 1), 70m),
    };

    [Fact]
    public void Region_then_day_then_clearing_the_region()
    {
        DashboardView view = DashboardFactory.Create(Orders);
        view.Filter.Select("South");
        view.Chart.ClickDay(new DateOnly(2026, 12, 1));

        Assert.Equal(new[] { 3 }, view.Table.VisibleOrders.Select(o => o.Id));
        Assert.Equal("1 orders, 70.00 total", view.Summary.Text);
        Assert.Equal(new DateOnly(2026, 12, 1), view.Chart.HighlightedDay);

        view.Filter.Select(null);

        Assert.Null(view.Chart.Region);
        Assert.Null(view.Chart.HighlightedDay);
        Assert.Equal(3, view.Table.VisibleOrders.Count);
        Assert.Equal("3 orders, 220.00 total", view.Summary.Text);
        Assert.Null(view.Filter.SelectedRegion);
    }

    [Fact]
    public void Day_click_without_a_region()
    {
        DashboardView view = DashboardFactory.Create(Orders);
        view.Chart.ClickDay(new DateOnly(2026, 12, 1));

        Assert.Equal(new[] { 1, 3 }, view.Table.VisibleOrders.Select(o => o.Id));
        Assert.Equal("2 orders, 170.00 total", view.Summary.Text);
    }

    [Fact]
    public void Selecting_an_order_after_filtering()
    {
        DashboardView view = DashboardFactory.Create(Orders);
        view.Filter.Select("North");
        view.Table.SelectOrder(2);

        Assert.Equal(2, view.Table.SelectedOrder!.Id);
        Assert.Equal(new DateOnly(2026, 12, 2), view.Chart.HighlightedDay);
        Assert.Equal("Order 2: 50.00 on 2026-12-02 (North)", view.Summary.Text);
        Assert.Equal(new DateOnly(2026, 12, 1), view.Chart.Points.Keys.Min());
    }
}
