namespace Promo.Api.Contracts;

public sealed record Coupon(
    int Id,
    string Code,
    string? Description,
    decimal DiscountPercent,
    DateTimeOffset? ExpiresAt,
    int? MaxRedemptions,
    int CampaignId,
    bool Active);

public sealed record CreateCouponRequest(
    string Code,
    string? Description,
    decimal DiscountPercent,
    DateTimeOffset? ExpiresAt,
    int? MaxRedemptions,
    int CampaignId);

public sealed record UpdateCouponRequest(
    string? Description,
    decimal? DiscountPercent,
    DateTimeOffset? ExpiresAt,
    int? MaxRedemptions);

public sealed record ReplaceCouponRequest(
    string Code,
    decimal DiscountPercent,
    DateTimeOffset? ExpiresAt,
    int? MaxRedemptions);
