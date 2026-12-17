namespace Fleet.Api.Contracts;

public sealed record Vehicle(string Id, string Plate, string Model, string? AssignedDriverId, string Depot, DateTimeOffset UpdateTime);

public sealed record UpdateVehicleRequest(string? AssignedDriverId, string? Depot);
