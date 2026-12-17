using System.Collections.Concurrent;
using Fleet.Api.Contracts;

namespace Fleet.Api.Endpoints;

public static class VehicleEndpoints
{
    private static readonly ConcurrentDictionary<string, Vehicle> Vehicles = new()
    {
        ["veh_1"] = new("veh_1", "B-FL 1001", "eSprinter", null, "Berlin-Nord", DateTimeOffset.UnixEpoch),
    };

    public static IEndpointRouteBuilder MapVehicleEndpoints(this IEndpointRouteBuilder app)
    {
        var vehicles = app.MapGroup("/v1/vehicles");

        vehicles.MapGet("/{vehicleId}", (string vehicleId) =>
            Vehicles.TryGetValue(vehicleId, out var v) ? Results.Ok(v) : Results.NotFound());

        vehicles.MapPatch("/{vehicleId}", (string vehicleId, UpdateVehicleRequest r) =>
        {
            if (!Vehicles.TryGetValue(vehicleId, out var v)) return Results.NotFound();
            v = v with
            {
                AssignedDriverId = r.AssignedDriverId ?? v.AssignedDriverId,
                Depot = r.Depot ?? v.Depot,
                UpdateTime = DateTimeOffset.UtcNow,
            };
            Vehicles[vehicleId] = v;
            return Results.Ok(v);
        });

        return app;
    }
}
