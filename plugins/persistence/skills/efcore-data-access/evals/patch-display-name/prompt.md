# Repair a disconnected board card rename

The board API reloads a card on each edit. A stale browser tab can overwrite a rename made by another editor. Repair `Patch.cs` in this .NET 11 / EF Core 10 SQLite fixture. Keep the existing public signature and model. The authenticated tenant is supplied by the caller, and each operation owns a fresh context.

- Return `Invalid` for a nonpositive expected version or a missing, blank or over-60-character display name after trimming.
- Return `NotFound` for a missing card or a card belonging to a different tenant.
- Apply an edit only if the stored version still equals the request's expected version at the time of the write. A mismatch returns `Conflict`. A stale request whose display name now matches the stored name still conflicts.
- On success, store the trimmed display name, advance `Version` by one and return `Applied`. A valid request advances the version even when the trimmed name is unchanged. Preserve the other fields and rows.

Run `dotnet run --project App.csproj` for the fixture. It uses its own in-memory SQLite connection.
