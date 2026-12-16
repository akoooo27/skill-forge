namespace Reporting.Storage;

/// <summary>Templates shipped inside the application. They are read-only by nature.</summary>
public sealed class BundledTemplateStore : IFileStore
{
    private readonly IReadOnlyDictionary<string, string> _templates;

    public BundledTemplateStore(IReadOnlyDictionary<string, string> templates) => _templates = templates;

    public bool Exists(string path) => _templates.ContainsKey(path);

    public string ReadAllText(string path) =>
        _templates.TryGetValue(path, out string? contents) ? contents : throw new FileNotFoundException(path);

    public IEnumerable<string> List(string prefix) =>
        _templates.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Order(StringComparer.OrdinalIgnoreCase);

    public void WriteAllText(string path, string contents) =>
        throw new NotSupportedException("Bundled templates are read-only.");

    public void Delete(string path) =>
        throw new NotSupportedException("Bundled templates are read-only.");
}
