namespace Reporting.Storage;

public interface IFileStore
{
    bool Exists(string path);

    string ReadAllText(string path);

    IEnumerable<string> List(string prefix);

    void WriteAllText(string path, string contents);

    void Delete(string path);
}
