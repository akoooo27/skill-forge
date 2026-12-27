using Microsoft.EntityFrameworkCore.Migrations;

partial class RequireDispatchKey : Migration {
    protected override void Up(MigrationBuilder m) {
        m.AlterColumn<string>("ExternalKey", "Dispatches", maxLength: 80, nullable: false, defaultValue: "",
            oldClrType: typeof(string), oldMaxLength: 80, oldNullable: true);
        m.CreateIndex("UX_Dispatches_Tenant_ExternalKey", "Dispatches", new[] { "TenantId", "ExternalKey" },
            unique: true);
    }
}
