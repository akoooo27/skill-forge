namespace Reporting.Storage;

public sealed class ReportPublisher
{
    private readonly IFileStore _output;

    public ReportPublisher(IFileStore output) => _output = output;

    public string Publish(string reportName, string body, DateOnly date)
    {
        string path = $"reports/{date:yyyy-MM-dd}/{reportName}.txt";
        _output.WriteAllText(path, body);
        return path;
    }

    public int PurgeBefore(DateOnly cutoff)
    {
        var stale = _output.List("reports/")
            .Where(p => DateOnly.TryParse(p.Split('/')[1], out DateOnly d) && d < cutoff)
            .ToList();
        foreach (string path in stale)
        {
            _output.Delete(path);
        }

        return stale.Count;
    }
}
