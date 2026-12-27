using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

[DbContext(typeof(InvoiceDb))]
[Migration(Id)]
public sealed class RenameInvoiceNumber : Migration
{
    public const string Id = "20261202000000_RenameInvoiceNumber";

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("IX_Invoices_Lookup", "Invoices");
        migrationBuilder.DropColumn("ExternalNumber", "Invoices");
        migrationBuilder.AddColumn<string>("InvoiceNumber", "Invoices", type: "TEXT", nullable: false, defaultValue: "");
        migrationBuilder.CreateIndex("IX_Invoices_Lookup", "Invoices", new[] { "CustomerId", "InvoiceNumber" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("IX_Invoices_Lookup", "Invoices");
        migrationBuilder.DropColumn("InvoiceNumber", "Invoices");
        migrationBuilder.AddColumn<string>("ExternalNumber", "Invoices", type: "TEXT", nullable: false, defaultValue: "");
        migrationBuilder.CreateIndex("IX_Invoices_Lookup", "Invoices", new[] { "CustomerId", "ExternalNumber" });
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        InvoiceModel.Configure(modelBuilder, nameof(Invoice.InvoiceNumber));
}
