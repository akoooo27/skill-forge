namespace Reporting.Storage;

public sealed class TemplateLoader
{
    private readonly IFileStore _store;

    public TemplateLoader(IFileStore store) => _store = store;

    public string Load(string name)
    {
        string path = $"templates/{name}.txt";
        return _store.Exists(path) ? _store.ReadAllText(path) : _store.ReadAllText("templates/default.txt");
    }
}
