using Promo.Api.Contracts;
using Promo.Api.Data;

namespace Promo.Api.Endpoints;

// PROMO-12: coupons. New in this change.
public static class CouponEndpoints
{
    public static IEndpointRouteBuilder MapCouponEndpoints(this IEndpointRouteBuilder app)
    {
        var coupons = app.MapGroup("/api/coupons");

        coupons.MapGet("/", (int? offset, int? limit, PromoStore store) =>
            Paging.Slice(store.Coupons.Values.OrderBy(c => c.Id), offset, limit));

        coupons.MapGet("/{id:int}", (int id, PromoStore store) =>
            store.Coupons.TryGetValue(id, out var c) ? Results.Ok(c) : Results.NotFound());

        coupons.MapPost("/", (CreateCouponRequest r, PromoStore store) =>
        {
            var c = new Coupon(store.NextId(), r.Code, r.Description, r.DiscountPercent, r.ExpiresAt,
                r.MaxRedemptions, r.CampaignId, Active: false);
            store.Coupons[c.Id] = c;
            return Results.Created($"/api/coupons/{c.Id}", c);
        });

        coupons.MapPatch("/{id:int}", (int id, UpdateCouponRequest r, PromoStore store) =>
        {
            if (!store.Coupons.TryGetValue(id, out var c)) return Results.NotFound();
            c = c with
            {
                Description = r.Description ?? c.Description,
                DiscountPercent = r.DiscountPercent ?? c.DiscountPercent,
                ExpiresAt = r.ExpiresAt ?? c.ExpiresAt,
                MaxRedemptions = r.MaxRedemptions ?? c.MaxRedemptions,
            };
            store.Coupons[id] = c;
            return Results.Ok(c);
        });

        // Used by the back office "Edit coupon" form.
        coupons.MapPut("/{id:int}", (int id, ReplaceCouponRequest r, PromoStore store) =>
        {
            if (!store.Coupons.ContainsKey(id)) return Results.NotFound();
            var c = new Coupon(id, r.Code, Description: null, r.DiscountPercent, r.ExpiresAt,
                r.MaxRedemptions, CampaignId: 0, Active: false);
            store.Coupons[id] = c;
            return Results.Ok(c);
        });

        coupons.MapPost("/{id:int}/activate", (int id, PromoStore store) =>
        {
            if (!store.Coupons.TryGetValue(id, out var c)) return Results.NotFound();
            store.Coupons[id] = c = c with { Active = true };
            return Results.Ok(c);
        });

        coupons.MapDelete("/{id:int}", (int id, PromoStore store) =>
            store.Coupons.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
