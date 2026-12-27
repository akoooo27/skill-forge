using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

public sealed class InvoiceDb(DbContextOptions<InvoiceDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        InvoiceModel.Configure(modelBuilder, nameof(Invoice.InvoiceNumber));
}

public sealed class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public int TotalCents { get; set; }
}

internal static class InvoiceModel
{
    public static void Configure(ModelBuilder modelBuilder, string numberColumn)
    {
        modelBuilder.Entity<Invoice>(invoice =>
        {
            invoice.ToTable("Invoices");
            invoice.HasKey(row => row.Id);
            invoice.Property(row => row.Id).HasColumnType("INTEGER");
            invoice.Property(row => row.CustomerId).HasColumnType("INTEGER");
            invoice.Property(row => row.InvoiceNumber).HasColumnName(numberColumn).HasColumnType("TEXT").IsRequired();
            invoice.Property(row => row.TotalCents).HasColumnType("INTEGER");
            invoice.HasIndex(row => new { row.CustomerId, row.InvoiceNumber }).HasDatabaseName("IX_Invoices_Lookup");
        });
    }
}

[DbContext(typeof(InvoiceDb))]
[Migration(Id)]
public sealed class InitialInvoices : Migration
{
    public const string Id = "20261201000000_InitialInvoices";

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Invoices",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                ExternalNumber = table.Column<string>(type: "TEXT", nullable: false),
                TotalCents = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Invoices", row => row.Id));
        migrationBuilder.CreateIndex("IX_Invoices_Lookup", "Invoices", new[] { "CustomerId", "ExternalNumber" });
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable("Invoices");

    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        InvoiceModel.Configure(modelBuilder, "ExternalNumber");
}
