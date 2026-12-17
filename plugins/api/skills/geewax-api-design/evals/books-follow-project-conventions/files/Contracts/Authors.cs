namespace Shelf.Api.Contracts;

public sealed record Author(Guid Id, string Name, string Country, bool Retired);

public sealed record CreateAuthorRequest(string Name, string Country);

// PATCH body: only the fields that are present (non-null) change.
public sealed record UpdateAuthorRequest(string? Name, string? Country);
