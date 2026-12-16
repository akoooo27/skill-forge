using Reporting;
using Reporting.Storage;

namespace Reporting.Tests;

public class StorageTests
{
    [Fact]
    public void A_missing_template_falls_back_to_the_default()
    {
        var loader = new TemplateLoader(new BundledTemplateStore(new Dictionary<string, string>
        {
            ["templates/default.txt"] = "DEFAULT",
            ["templates/sales.txt"] = "SALES",
        }));

        Assert.Equal("SALES", loader.Load("sales"));
        Assert.Equal("DEFAULT", loader.Load("inventory"));
    }

    [Fact]
    public void Publishing_writes_the_report_under_its_date()
    {
        var output = new InMemoryFileStore();
        var publisher = new ReportPublisher(output);

        string path = publisher.Publish("sales", "body", new DateOnly(2026, 12, 1));

        Assert.Equal("reports/2026-12-01/sales.txt", path);
        Assert.Equal("body", output.ReadAllText(path));
    }

    [Fact]
    public void Purging_deletes_only_reports_older_than_the_cutoff()
    {
        var output = new InMemoryFileStore();
        var publisher = new ReportPublisher(output);
        publisher.Publish("a", "1", new DateOnly(2026, 11, 1));
        publisher.Publish("b", "2", new DateOnly(2026, 12, 1));

        int purged = publisher.PurgeBefore(new DateOnly(2026, 11, 15));

        Assert.Equal(1, purged);
        Assert.Equal(new[] { "reports/2026-12-01/b.txt" }, output.List("reports/"));
    }

    [Fact]
    public void The_module_wires_templates_and_output_separately()
    {
        var output = new InMemoryFileStore();
        var (loader, publisher) = ReportingModule.Create(
            new Dictionary<string, string> { ["templates/default.txt"] = "T" }, output);

        publisher.Publish("x", loader.Load("x"), new DateOnly(2026, 12, 2));

        Assert.True(output.Exists("reports/2026-12-02/x.txt"));
    }
}
