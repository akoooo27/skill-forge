namespace Reporting.Storage;

/// <summary>Read-write store. Production uses a blob-backed equivalent; this one backs local runs and tests.</summary>
public sealed class InMemoryFileStore : IFileStore
{
    private readonly Dictionary<string, string> _files = new(StringComparer.OrdinalIgnoreCase);

    public bool Exists(string path) => _files.ContainsKey(path);

    public string ReadAllText(string path) =>
        _files.TryGetValue(path, out string? contents) ? contents : throw new FileNotFoundException(path);

    public IEnumerable<string> List(string prefix) =>
        _files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Order(StringComparer.OrdinalIgnoreCase);

    public void WriteAllText(string path, string contents) => _files[path] = contents;

    public void Delete(string path) => _files.Remove(path);
}
