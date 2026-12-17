using Promo.Api.Contracts;
using Promo.Api.Data;

namespace Promo.Api.Endpoints;

public static class CampaignEndpoints
{
    public static IEndpointRouteBuilder MapCampaignEndpoints(this IEndpointRouteBuilder app)
    {
        var campaigns = app.MapGroup("/api/campaigns");

        campaigns.MapGet("/", (int? offset, int? limit, PromoStore store) =>
            Paging.Slice(store.Campaigns.Values.OrderBy(c => c.Id), offset, limit));

        campaigns.MapGet("/{id:int}", (int id, PromoStore store) =>
            store.Campaigns.TryGetValue(id, out var c) ? Results.Ok(c) : Results.NotFound());

        campaigns.MapPost("/", (CreateCampaignRequest r, PromoStore store) =>
        {
            var c = new Campaign(store.NextId(), r.Name, r.StartsOn, r.EndsOn, Active: false);
            store.Campaigns[c.Id] = c;
            return Results.Created($"/api/campaigns/{c.Id}", c);
        });

        campaigns.MapPatch("/{id:int}", (int id, UpdateCampaignRequest r, PromoStore store) =>
        {
            if (!store.Campaigns.TryGetValue(id, out var c)) return Results.NotFound();
            c = c with
            {
                Name = r.Name ?? c.Name,
                StartsOn = r.StartsOn ?? c.StartsOn,
                EndsOn = r.EndsOn ?? c.EndsOn,
            };
            store.Campaigns[id] = c;
            return Results.Ok(c);
        });

        campaigns.MapPost("/{id:int}/activate", (int id, PromoStore store) =>
        {
            if (!store.Campaigns.TryGetValue(id, out var c)) return Results.NotFound();
            store.Campaigns[id] = c = c with { Active = true };
            return Results.Ok(c);
        });

        campaigns.MapDelete("/{id:int}", (int id, PromoStore store) =>
            store.Campaigns.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
