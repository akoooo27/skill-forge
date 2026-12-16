using Reporting.Storage;

namespace Reporting;

/// <summary>Composition root for the reporting feature.</summary>
public static class ReportingModule
{
    public static (TemplateLoader Loader, ReportPublisher Publisher) Create(
        IReadOnlyDictionary<string, string> bundledTemplates,
        InMemoryFileStore outputStore)
    {
        var templates = new BundledTemplateStore(bundledTemplates);
        return (new TemplateLoader(templates), new ReportPublisher(outputStore));
    }
}
