namespace Customers.Api.Contracts;

public enum CustomerTier { Free = 0, Pro = 1, Enterprise = 2 }

public sealed record CustomerDto(
    string Id,
    string CustomerName,
    string Email,
    CustomerTier Tier,          // serialized as a number (0, 1, 2)
    DateTimeOffset CreatedAt);

public sealed record CustomerPage(IReadOnlyList<CustomerDto> Items, string? NextPageToken);
