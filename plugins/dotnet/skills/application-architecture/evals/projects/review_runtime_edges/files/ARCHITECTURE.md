# Local architecture policy

- Feature code may reference the shared `Contracts` project and the .NET BCL.
- ASP.NET Core hosting types are allowed only in the web entry point (`Web`).
- Logging abstractions from `Microsoft.Extensions.Logging` are allowed in any project.
- Feature/domain projects must not reference the web entry point or another feature's implementation.
- Keep persistence and transport details behind feature-owned interfaces where practical.
