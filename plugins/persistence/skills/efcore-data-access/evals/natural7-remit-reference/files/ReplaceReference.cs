using Microsoft.EntityFrameworkCore.Migrations;

namespace Harbor.Payouts.Migrations;

public sealed class ReplaceReference : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn("Reference", "Remittances", "BankReference");
        migrationBuilder.AddColumn<string>(
            name: "BankReferenceOrigin",
            table: "Remittances",
            type: "nvarchar(16)",
            nullable: false,
            defaultValue: "portal");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn("BankReferenceOrigin", "Remittances");
        migrationBuilder.RenameColumn("BankReference", "Remittances", "Reference");
    }
}
