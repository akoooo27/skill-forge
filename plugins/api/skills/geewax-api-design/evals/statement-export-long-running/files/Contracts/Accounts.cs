namespace Ledger.Api.Contracts;

public sealed record Account(string Id, string DisplayName, string Currency, DateTimeOffset OpenedAt);

public sealed record Transaction(
    string Id,
    string AccountId,
    decimal Amount,
    string Currency,
    string Description,
    DateTimeOffset BookedAt);

public sealed record ListTransactionsResponse(IReadOnlyList<Transaction> Results, string NextPageToken);
