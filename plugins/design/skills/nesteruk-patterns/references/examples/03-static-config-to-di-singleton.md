# Example 3: static singleton → container lifetime (application settings)

**Request.** "`AppSettings.Instance` loads `settings.json` once and is read from 40 places. Our tests can't use different settings. Fix it without breaking callers all at once."

**Gate.** Present force: tests already can't substitute the settings; a hard dependency on a static is the problem the book describes for Singleton (ch6 The Trouble with Singleton, pp. 117–121). **Passes.**

**Symptom.** "Global static access to one instance; tests can't replace it" → Singleton card.

**Book's form.** Keep one instance, but let the container own the lifetime and inject an interface: the book shows the database singleton replaced by an interface registered as a single instance in the container (ch6 Singleton in Dependency Injection, p. 127) and names DIP as the remedy (ch6 Summary, p. 130). The book uses Autofac; this project uses Microsoft.Extensions.DependencyInjection, so `SingleInstance()` becomes `AddSingleton` (`stacks/dotnet.md` §4).

**Scope.** Introduce the interface and registration, migrate the class being touched, and keep `AppSettings.Instance` working (now delegating) so the other 39 call sites can move later. Report the remaining call sites.

```csharp
public interface IAppSettings
{
    string ConnectionString { get; }
    int PageSize { get; }
}

public sealed class JsonAppSettings : IAppSettings
{
    public JsonAppSettings(string connectionString, int pageSize)
    {
        ConnectionString = connectionString;
        PageSize = pageSize;
    }

    public string ConnectionString { get; }
    public int PageSize { get; }
}

public sealed class ReportService
{
    private readonly IAppSettings _settings;

    public ReportService(IAppSettings settings) => _settings = settings;

    public int RowsPerPage() => _settings.PageSize;
}

// Registration (Microsoft.Extensions.DependencyInjection), shown as a comment to keep the snippet dependency-free:
// services.AddSingleton<IAppSettings>(_ => new JsonAppSettings(config["Db"]!, 50));
// services.AddTransient<ReportService>();
```

**Report excerpt.** "Singleton (ch6): one instance stays, owned by the container (p. 127); consumers depend on `IAppSettings` (DIP, p. 130). Migrated `ReportService`; 39 call sites still use `AppSettings.Instance`, which now forwards to the same instance."
