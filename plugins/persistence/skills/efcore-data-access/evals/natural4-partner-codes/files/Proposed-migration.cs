public partial class AddPartnerNormalizedCode : Migration {
    protected override void Up(MigrationBuilder m) {
        m.AddColumn<string>(name: "NormalizedCode", table: "Partners", type: "character varying(40)",
            nullable: false, defaultValue: "");
        m.Sql("UPDATE \"Partners\" SET \"NormalizedCode\" = upper(\"Code\" COLLATE \"C\")");
        m.Sql("CREATE UNIQUE INDEX CONCURRENTLY \"UX_Partners_NormalizedCode\" ON \"Partners\" (\"NormalizedCode\")");
    }
    protected override void Down(MigrationBuilder m) {
        m.Sql("DROP INDEX IF EXISTS \"UX_Partners_NormalizedCode\"");
        m.DropColumn(name: "NormalizedCode", table: "Partners");
    }
}
// Review copy: quoted identifiers above represent the intended SQL strings.
