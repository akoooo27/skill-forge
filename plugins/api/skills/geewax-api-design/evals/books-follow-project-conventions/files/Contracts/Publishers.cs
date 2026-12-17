namespace Shelf.Api.Contracts;

public sealed record Publisher(Guid Id, string Name, string City);

public sealed record CreatePublisherRequest(string Name, string City);

public sealed record UpdatePublisherRequest(string? Name, string? City);
