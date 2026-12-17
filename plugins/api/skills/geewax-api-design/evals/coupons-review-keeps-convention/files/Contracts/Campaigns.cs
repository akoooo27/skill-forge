namespace Promo.Api.Contracts;

public sealed record Campaign(int Id, string Name, DateOnly StartsOn, DateOnly EndsOn, bool Active);

public sealed record CreateCampaignRequest(string Name, DateOnly StartsOn, DateOnly EndsOn);

public sealed record UpdateCampaignRequest(string? Name, DateOnly? StartsOn, DateOnly? EndsOn);
