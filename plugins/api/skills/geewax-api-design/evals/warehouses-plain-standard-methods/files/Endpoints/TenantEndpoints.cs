using Depot.Api.Contracts;

namespace Depot.Api.Endpoints;

public static class TenantEndpoints
{
    public static IEndpointRouteBuilder MapTenantEndpoints(this IEndpointRouteBuilder app)
    {
        var tenants = app.MapGroup("/v1/tenants");

        tenants.MapGet("/{tenantId}", (string tenantId) =>
            tenantId == "t-demo"
                ? Results.Ok(new Tenant(tenantId, "Demo Logistics", "standard"))
                : Results.NotFound());

        return app;
    }
}
