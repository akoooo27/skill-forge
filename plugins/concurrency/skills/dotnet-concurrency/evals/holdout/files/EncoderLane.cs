#nullable enable
using System;
using System.Threading;

namespace Transcoding;

public sealed record LaneSnapshot(string Preset, string? JobId)
{
    public bool IsIdle => JobId is null;
}

public sealed class EncoderLane(string preset)
{
    private LaneSnapshot _current = new(preset, JobId: null);

    public LaneSnapshot Inspect() => Volatile.Read(ref _current);

    public IDisposable? TryReserve(LaneSnapshot observed, string jobId)
    {
        ArgumentNullException.ThrowIfNull(observed);
        ArgumentException.ThrowIfNullOrWhiteSpace(jobId);
        if (!observed.IsIdle)
            return null;

        var busy = observed with { JobId = jobId };
        var prior = Interlocked.CompareExchange(ref _current, busy, observed);
        if (prior != observed)
            return null;

        return new Lease(this, busy);
    }

    private sealed class Lease(EncoderLane lane, LaneSnapshot busy) : IDisposable
    {
        public void Dispose()
        {
            var idle = busy with { JobId = null };
            Interlocked.CompareExchange(ref lane._current, idle, busy);
        }
    }
}
