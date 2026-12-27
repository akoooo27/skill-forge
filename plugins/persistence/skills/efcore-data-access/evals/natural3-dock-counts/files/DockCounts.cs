using Microsoft.EntityFrameworkCore;

namespace Quaylane.Operations;

public sealed class Dock
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public bool IsOpen { get; set; }
    public List<Appointment> Appointments { get; set; } = [];
}

public sealed class Appointment
{
    public long Id { get; set; }
    public int DockId { get; set; }
    public DateTime StartsAtUtc { get; set; }
}

public sealed record DockCount(string DockCode, int Arrivals);

public sealed class DockCounts(OperationsDb db)
{
    public Task<List<DockCount>> GetAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct)
    {
        return db.Docks
            .Where(dock => dock.IsOpen)
            .OrderBy(dock => dock.Code)
            .Select(dock => new DockCount(dock.Code, dock.Appointments.Count(appointment =>
                appointment.StartsAtUtc >= fromUtc && appointment.StartsAtUtc < toUtc)))
            .ToListAsync(ct);
    }
}
