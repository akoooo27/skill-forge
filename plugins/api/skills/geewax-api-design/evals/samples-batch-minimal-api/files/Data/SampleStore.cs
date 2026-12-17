using System.Collections.Concurrent;
using Lims.Api.Contracts;

namespace Lims.Api.Data;

public sealed class SampleStore
{
    private readonly ConcurrentDictionary<string, Sample> _samples = new();

    public Sample? Get(string labId, string id) =>
        _samples.TryGetValue(id, out var s) && s.LabId == labId ? s : null;

    public IReadOnlyList<Sample> ListAfter(string labId, string? afterId, int count) =>
        _samples.Values
            .Where(s => s.LabId == labId && (afterId is null || string.CompareOrdinal(s.Id, afterId) > 0))
            .OrderBy(s => s.Id, StringComparer.Ordinal)
            .Take(count)
            .ToList();

    public void Put(Sample sample) => _samples[sample.Id] = sample;
}
