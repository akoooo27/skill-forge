namespace Lims.Api.Contracts;

// Status values: "registered", "received", "in_testing", "reported", "discarded".
// Status is a string so new values can be added without breaking clients.
public sealed record Sample(
    string Id,              // "smp_" + 10 random base32 chars, server generated
    string LabId,
    string Barcode,
    string Status,
    string? Notes,
    DateTimeOffset CreateTime,
    DateTimeOffset UpdateTime);

public sealed record ListSamplesResponse(IReadOnlyList<Sample> Results, string NextPageToken);

// PATCH body: a null property means "leave unchanged".
public sealed record UpdateSampleRequest(string? Status, string? Notes);
