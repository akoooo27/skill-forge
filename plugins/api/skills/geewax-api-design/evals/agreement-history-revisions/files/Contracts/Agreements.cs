namespace Agreements.Api.Contracts;

public sealed record Agreement(
    string Id,
    string Title,
    string CounterpartyName,
    string Terms,
    string Status,
    DateTimeOffset CreateTime,
    DateTimeOffset UpdateTime);

public sealed record CreateAgreementRequest(string Title, string CounterpartyName, string Terms);

public sealed record UpdateAgreementRequest(string? Title, string? CounterpartyName, string? Terms);

public sealed record ListAgreementsResponse(IReadOnlyList<Agreement> Results, string NextPageToken);
