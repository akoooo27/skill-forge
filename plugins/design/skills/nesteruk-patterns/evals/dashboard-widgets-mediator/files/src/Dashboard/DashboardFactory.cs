using Dashboard.Widgets;

namespace Dashboard;

public sealed record DashboardView(RegionFilter Filter, SalesChart Chart, OrdersTable Table, SummaryBar Summary);

public static class DashboardFactory
{
    public static DashboardView Create(IReadOnlyList<Order> orders)
    {
        var summary = new SummaryBar();
        var table = new OrdersTable(orders) { Summary = summary };
        var chart = new SalesChart(orders) { Table = table, Summary = summary };
        table.Chart = chart;
        var filter = new RegionFilter { Chart = chart, Table = table, Summary = summary };
        summary.ShowTotals(table.VisibleOrders);
        return new DashboardView(filter, chart, table, summary);
    }
}
