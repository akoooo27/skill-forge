using Dashboard;

namespace Dashboard.Tests;

public class DashboardTests
{
    private static readonly Order[] Orders =
    {
        new(1, "North", new DateOnly(2026, 12, 1), 100m),
        new(2, "North", new DateOnly(2026, 12, 2), 50m),
        new(3, "South", new DateOnly(2026, 12, 1), 70m),
    };

    [Fact]
    public void Initially_everything_is_shown()
    {
        DashboardView view = DashboardFactory.Create(Orders);

        Assert.Equal(3, view.Table.VisibleOrders.Count);
        Assert.Equal("3 orders, 220.00 total", view.Summary.Text);
    }

    [Fact]
    public void Selecting_a_region_filters_the_chart_table_and_summary()
    {
        DashboardView view = DashboardFactory.Create(Orders);

        view.Filter.Select("North");

        Assert.Equal("North", view.Chart.Region);
        Assert.Equal(new[] { 1, 2 }, view.Table.VisibleOrders.Select(o => o.Id));
        Assert.Equal("2 orders, 150.00 total", view.Summary.Text);
    }

    [Fact]
    public void Clicking_a_day_narrows_the_table_and_updates_the_summary()
    {
        DashboardView view = DashboardFactory.Create(Orders);
        view.Filter.Select("North");

        view.Chart.ClickDay(new DateOnly(2026, 12, 2));

        Assert.Equal(new[] { 2 }, view.Table.VisibleOrders.Select(o => o.Id));
        Assert.Equal("1 orders, 50.00 total", view.Summary.Text);
    }

    [Fact]
    public void Selecting_an_order_highlights_its_day_and_describes_it()
    {
        DashboardView view = DashboardFactory.Create(Orders);

        view.Table.SelectOrder(3);

        Assert.Equal(new DateOnly(2026, 12, 1), view.Chart.HighlightedDay);
        Assert.Equal("Order 3: 70.00 on 2026-12-01 (South)", view.Summary.Text);
    }
}
