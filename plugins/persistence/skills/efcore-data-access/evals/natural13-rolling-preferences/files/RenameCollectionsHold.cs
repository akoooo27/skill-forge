using Microsoft.EntityFrameworkCore.Migrations;

namespace Billing.Next.Migrations;

public partial class RenameCollectionsHold : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.DropColumn(name: "SuppressCollections", table: "Accounts");
        migration.AddColumn<bool>(
            name: "PaymentHold", table: "Accounts",
            type: "bit", nullable: false, defaultValue: false);
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropColumn(name: "PaymentHold", table: "Accounts");
        migration.AddColumn<bool>(
            name: "SuppressCollections", table: "Accounts",
            type: "bit", nullable: false, defaultValue: false);
    }
}
