using Microsoft.EntityFrameworkCore;

public sealed class BoardDb(DbContextOptions<BoardDb> options) : DbContext(options)
{
    public DbSet<Card> Cards => Set<Card>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Card>().Property(card => card.Version).IsConcurrencyToken();
}

public sealed class Card
{
    public int Id { get; set; }
    public string Tenant { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string InternalCode { get; set; } = "";
    public int Version { get; set; }
}

public sealed record RenameCard(string? DisplayName, int ExpectedVersion);
public enum PatchOutcome { Applied, Invalid, NotFound, Conflict }
