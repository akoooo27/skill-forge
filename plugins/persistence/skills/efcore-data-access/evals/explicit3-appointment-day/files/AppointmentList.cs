using Microsoft.EntityFrameworkCore;

namespace FernLine.Depots;

public sealed class DepotAppointment
{
    public long Id { get; set; }
    public int DepotId { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public required string Lane { get; set; }
}

public sealed record AppointmentRow(long Id, DateTime StartsAtUtc, string Lane);

public sealed class AppointmentList(DepotDb db)
{
    // The controller has authenticated the depot assignment before dispatch.
    public Task<List<AppointmentRow>> ForDayAsync(
        int depotId, DateOnly day, TimeZoneInfo depotZone, CancellationToken ct)
    {
        var start = day.ToDateTime(TimeOnly.MinValue);
        var end = start.AddDays(1);

        return db.Appointments
            .Where(row => row.DepotId == depotId
                && row.StartsAtUtc >= start && row.StartsAtUtc < end)
            .OrderBy(row => row.StartsAtUtc)
            .ThenBy(row => row.Id)
            .Select(row => new AppointmentRow(row.Id, row.StartsAtUtc, row.Lane))
            .ToListAsync(ct);
    }
}
