using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PalletWorks.Picking;

public sealed class AddPickShift : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ShiftCode", table: "PickTasks", type: "varchar(5)",
            maxLength: 5, nullable: false, defaultValue: "DAY");
    }
}

public sealed class LegacySchedule(LegacyPickingDb db)
{
    public async Task CreateAsync(int id, DateTime scheduledUtc, CancellationToken ct)
    {
        db.PickTasks.Add(new() { Id = id, ScheduledUtc = scheduledUtc });
        await db.SaveChangesAsync(ct);
    }

    public async Task RescheduleAsync(int id, DateTime scheduledUtc, CancellationToken ct)
    {
        var task = await db.PickTasks.SingleAsync(task => task.Id == id, ct);
        task.ScheduledUtc = scheduledUtc;
        await db.SaveChangesAsync(ct);
    }
}

public sealed class ProposedSchedule(PickingDb db)
{
    public async Task CreateAsync(int id, DateTime scheduledUtc, CancellationToken ct)
    {
        db.PickTasks.Add(new()
        {
            Id = id,
            ScheduledUtc = scheduledUtc,
            ShiftCode = scheduledUtc.Hour is >= 6 and < 18 ? "DAY" : "NIGHT"
        });
        await db.SaveChangesAsync(ct);
    }
}
