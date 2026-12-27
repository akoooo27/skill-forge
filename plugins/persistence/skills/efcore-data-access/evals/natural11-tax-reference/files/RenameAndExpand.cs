using Microsoft.EntityFrameworkCore.Migrations;

namespace Billing;

public sealed class RenameAndExpand : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.DropIndex("UX_Invoices_OrgId_TaxCode", "Invoices");
        migration.DropColumn("TaxCode", "Invoices");
        migration.AddColumn<string>("TaxRef", "Invoices", type: "nvarchar(80)",
            maxLength: 80, nullable: false, defaultValue: "");
        migration.CreateIndex("UX_Invoices_OrgId_TaxRef", "Invoices",
            new[] { "OrgId", "TaxRef" }, unique: true);
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropIndex("UX_Invoices_OrgId_TaxRef", "Invoices");
        migration.DropColumn("TaxRef", "Invoices");
        migration.AddColumn<string>("TaxCode", "Invoices", type: "nvarchar(40)",
            maxLength: 40, nullable: false, defaultValue: "");
        migration.CreateIndex("UX_Invoices_OrgId_TaxCode", "Invoices",
            new[] { "OrgId", "TaxCode" }, unique: true);
    }
}
