using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

// Separate, generated database names for the two upgrade paths.
sealed class Registry(string suffix) : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder b) => Lab.Configure(b, suffix);
    public string[] Rows() => Database.SqlQueryRaw<string>(
        """SELECT "DisplayName" AS "Value" FROM "Clients" ORDER BY "Id" """).ToArray();
    public void Seed()
    {
        Database.Migrate(Original.Id);
        Database.ExecuteSqlRaw("""
            INSERT INTO "Clients" ("Id","Name") VALUES (8,'Ari'),(11,'Lin')
            """);
    }
}

[DbContext(typeof(Registry)), Migration(Id)]
sealed class Original : Migration
{
    public const string Id = "20260101000000_Original";
    protected override void Up(MigrationBuilder b) =>
        b.CreateTable("Clients", c => new
        {
            Id = c.Column<int>(nullable: false),
            Name = c.Column<string>(nullable: false)
        }, constraints: c => c.PrimaryKey("PK_Clients", x => x.Id));
    protected override void Down(MigrationBuilder b) => b.DropTable("Clients");
}

[DbContext(typeof(Registry)), Migration(Id)]
sealed class Expand : Migration
{
    public const string Id = "20260102000000_Expand";
    protected override void Up(MigrationBuilder b) => b.AddColumn<string>("DisplayName", "Clients", nullable: true);
    protected override void Down(MigrationBuilder b) =>
        throw new NotSupportedException("New edits may exist only in DisplayName.");
}

[DbContext(typeof(Registry)), Migration(Id)]
sealed class Fill : Migration
{
    public const string Id = "20260103000000_Fill";
    protected override void Up(MigrationBuilder b) =>
        b.Sql("""UPDATE "Clients" SET "DisplayName" = "Name" WHERE "DisplayName" IS NULL""");
    protected override void Down(MigrationBuilder b) =>
        throw new NotSupportedException("Cannot distinguish copied values from edits.");
}

static partial class Scenarios
{
    public static void Evolution()
    {
        using (var broken = new Registry("_loss"))
        {
            broken.Seed();
            // Reproduce the effective DDL of a mistaken drop/add on this throwaway copy only.
            broken.Database.ExecuteSqlRaw("""ALTER TABLE "Clients" DROP COLUMN "Name" """);
            broken.Database.ExecuteSqlRaw("""ALTER TABLE "Clients" ADD COLUMN "DisplayName" TEXT NULL""");
            Lab.Check(broken.Rows().Length == 2 && broken.Rows().All(x => x is null),
                "drop/add kept row count but lost both names");
        }
        using (var stage = new Registry("_evolve"))
        {
            stage.Seed();
            stage.Database.Migrate(Expand.Id);
            Lab.Show("expand", "ADD \"DisplayName\"");
            // Old readers and writers still use the required Name during expansion.
            stage.Database.ExecuteSqlRaw("""INSERT INTO "Clients" ("Id","Name") VALUES (12,'Sam')""");
            // New writers must still satisfy Name while the old schema requires it.
            stage.Database.ExecuteSqlRaw("""INSERT INTO "Clients" ("Id","Name","DisplayName") VALUES (13,'Jo','Jo')""");
            Lab.Check(stage.Database.SqlQueryRaw<string>(
                """SELECT "Name" AS "Value" FROM "Clients" WHERE "Id"=13""").Single() == "Jo",
                "legacy reader saw new writer's insert");
            try
            {
                stage.Database.ExecuteSqlRaw("""INSERT INTO "Clients" ("Id","DisplayName") VALUES (14,'Uma')""");
                throw new InvalidOperationException("Unexpectedly accepted insert without Name");
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteExtendedErrorCode == 1299)
            {
                Lab.Check(ex.Message.Contains("Clients.Name"), "SQLite rejected missing Name (1299)");
            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == "23502")
            {
                Lab.Check(ex.ColumnName == "Name", "PostgreSQL rejected missing Name (23502)");
            }
            // A populated replacement can be stale. Fallback on null alone misses a later legacy edit.
            stage.Database.ExecuteSqlRaw("""UPDATE "Clients" SET "Name"='Jodi' WHERE "Id"=13""");
            string[] wrong = stage.Database.SqlQueryRaw<string>(
                """SELECT COALESCE("DisplayName","Name") AS "Value" FROM "Clients" ORDER BY "Id" """).ToArray();
            string[] current = stage.Database.SqlQueryRaw<string>(
                """SELECT "Name" AS "Value" FROM "Clients" ORDER BY "Id" """).ToArray();
            Lab.Check(wrong[3] == "Jo" && current.SequenceEqual(["Ari","Lin","Sam","Jodi"]),
                "old edit made new-first fallback stale, authoritative read saw Jodi");
            // All legacy work is now drained and edits paused. Reconcile populated differences
            // before switching authority. New readers can then use old values for gaps only.
            stage.Database.ExecuteSqlRaw("""
                UPDATE "Clients" SET "DisplayName"="Name" WHERE "DisplayName" <> "Name"
                """);
            Lab.Check(stage.Rows()[3] == "Jodi", "cutover reconciled late edit");
            // Resume new edits only. Simulate one such edit and an interrupted first batch.
            stage.Database.ExecuteSqlRaw("""UPDATE "Clients" SET "DisplayName"='Lina' WHERE "Id"=11""");
            stage.Database.ExecuteSqlRaw("""UPDATE "Clients" SET "DisplayName"="Name" WHERE "Id"=8""");
            Lab.Check(stage.Rows().Count(x => x is null) == 1, "interrupted copy detected");
        }
        using (var resume = new Registry("_evolve"))
        {
            resume.Database.Migrate(Fill.Id);
            Lab.Show("repair", "IS NULL");
            resume.Database.Migrate(Fill.Id);
            Lab.Check(resume.Rows().SequenceEqual(["Ari","Lina","Sam","Jodi"]) &&
                resume.Database.GetAppliedMigrations().SequenceEqual([Original.Id, Expand.Id, Fill.Id]),
                "resume preserved names, intervening edit and migration history");
        }
    }
}
