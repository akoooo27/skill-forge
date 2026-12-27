using Microsoft.EntityFrameworkCore.Migrations;

namespace DepotService.Migrations;

public sealed class RenameDepotCode : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DispatchCode", schema: "ops", table: "Depot", newName: "RoutingCode");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "RoutingCode", schema: "ops", table: "Depot", newName: "DispatchCode");
    }
}
