using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Mesa.Labs;

public sealed class Intake
{
    public long Id { get; set; }
    public int ClinicId { get; set; }
    public Guid SubmissionKey { get; set; }
    public string Barcode { get; set; } = "";
    public string PanelCode { get; set; } = "";
}

public sealed class OutboxEvent
{
    public long Id { get; set; }
    public long IntakeId { get; set; }
    public Intake Intake { get; set; } = null!;
    public string Body { get; set; } = "";
}

public sealed class IntakeDb(DbContextOptions<IntakeDb> options) : DbContext(options)
{
    public DbSet<Intake> Intakes => Set<Intake>();
    public DbSet<OutboxEvent> OutboxEvents => Set<OutboxEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Intake>().Property(i => i.Barcode).HasMaxLength(36);
        modelBuilder.Entity<Intake>().Property(i => i.PanelCode).HasMaxLength(16);
    }
}

public sealed record IntakeRequest(Guid SubmissionKey, string Barcode, string PanelCode);

public sealed class IntakeService(IntakeDb db)
{
    public async Task<long> RegisterAsync(int clinicId, IntakeRequest request, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var intake = new Intake
        {
            ClinicId = clinicId,
            SubmissionKey = request.SubmissionKey,
            Barcode = request.Barcode,
            PanelCode = request.PanelCode
        };
        db.Intakes.Add(intake);
        db.OutboxEvents.Add(new OutboxEvent
        {
            Intake = intake,
            Body = JsonSerializer.Serialize(new { request.Barcode, request.PanelCode })
        });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return intake.Id;
    }
}
