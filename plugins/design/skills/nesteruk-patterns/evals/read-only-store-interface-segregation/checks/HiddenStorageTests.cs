// Hidden checks for the eval grader. Not shown to the run.
using Reporting;
using Reporting.Storage;
using Xunit;

namespace Reporting.Tests.Hidden;

public class HiddenStorageTests
{
    private static readonly Dictionary<string, string> Templates = new()
    {
        ["templates/default.txt"] = "DEFAULT",
        ["templates/sales.txt"] = "SALES",
    };

    [Fact]
    public void Bundled_templates_load_with_fallback()
    {
        var loader = new TemplateLoader(new BundledTemplateStore(Templates));
        Assert.Equal("SALES", loader.Load("sales"));
        Assert.Equal("DEFAULT", loader.Load("missing"));
    }

    [Fact]
    public void Publisher_writes_and_purges_through_the_output_store()
    {
        var output = new InMemoryFileStore();
        var publisher = new ReportPublisher(output);
        string oldPath = publisher.Publish("daily", "old", new DateOnly(2026, 1, 1));
        string newPath = publisher.Publish("daily", "new", new DateOnly(2026, 6, 1));

        Assert.Equal("old", output.ReadAllText(oldPath));
        Assert.Equal(1, publisher.PurgeBefore(new DateOnly(2026, 3, 1)));
        Assert.False(output.Exists(oldPath));
        Assert.True(output.Exists(newPath));
    }

    [Fact]
    public void Module_still_composes_both()
    {
        var (loader, publisher) = ReportingModule.Create(Templates, new InMemoryFileStore());
        Assert.Equal("SALES", loader.Load("sales"));
        Assert.EndsWith("daily.txt", publisher.Publish("daily", "x", new DateOnly(2026, 2, 2)));
    }
}
