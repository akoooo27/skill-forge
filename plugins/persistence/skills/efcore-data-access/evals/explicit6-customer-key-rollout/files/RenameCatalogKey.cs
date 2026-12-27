using Microsoft.EntityFrameworkCore.Migrations;

namespace PartnerDirectory.Migrations;

public partial class RenameCatalogKey : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "ExternalKey", schema: "directory", table: "Customers", newName: "CustomerKey");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "CustomerKey", schema: "directory", table: "Customers", newName: "ExternalKey");
    }
}
