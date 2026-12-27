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
        migrationBuilder.RenameColumn("ExternalNumber", "Invoices", "InvoiceNumber");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn("InvoiceNumber", "Invoices", "ExternalNumber");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        InvoiceModel.Configure(modelBuilder, nameof(Invoice.InvoiceNumber));
}
