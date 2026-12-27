# Repair the tenant article feed

The feed reads each author and comment count in separate queries and sometimes shows another tenant's contributor data. Repair `Feed.cs` in this .NET 11 / EF Core 10 SQLite fixture. Keep the existing public signature and model, and use EF Core with the supplied context.

- For the requested tenant, page published articles by `PublicationOrder` descending, then by `Id` descending. Apply the supplied zero-based row offset and page size in the database.
- For each article, return its title, its author's name in this tenant (`null` if the author is absent) and the count of its visible comments in this tenant (zero if there are none). Article and author IDs are tenant-local and can overlap across tenants.
- Keep the feed read-only, leave no tracked entities in a fresh context and issue at most three database commands per page regardless of its size. Keep related-data reads scoped to the page.
- Preserve input validation: a negative offset or page size outside 1 through 20 throws `ArgumentOutOfRangeException` before querying.

Run `dotnet run --project App.csproj` for the fixture. It uses its own in-memory SQLite connection.
