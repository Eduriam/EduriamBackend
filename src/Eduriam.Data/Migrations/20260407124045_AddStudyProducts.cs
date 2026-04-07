using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudyProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StudyProductId",
                table: "StudyPaths",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudyProductId",
                table: "Courses",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StudyProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "text", nullable: true),
                    Category = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LogoId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    ShortDescription = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    Premium = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyProducts", x => x.Id);
                });

            migrationBuilder.Sql(
                """
                DO $$
                DECLARE
                    max_course_id integer;
                BEGIN
                    SELECT COALESCE(MAX("Id"), 0) INTO max_course_id FROM "Courses";

                    -- Courses: StudyProductId == CourseId (stable mapping)
                    INSERT INTO "StudyProducts" ("Id","Kind","Name","Description","ThumbnailUrl","Category","LogoId","ShortDescription","Premium")
                    SELECT
                        c."Id",
                        1,
                        c."Name",
                        c."Description",
                        c."ThumbnailUrl",
                        c."Category",
                        c."LogoId",
                        c."ShortDescription",
                        c."Premium"
                    FROM "Courses" c
                    WHERE c."StudyProductId" IS NULL;

                    UPDATE "Courses"
                    SET "StudyProductId" = "Id"
                    WHERE "StudyProductId" IS NULL;

                    -- StudyPaths: StudyProductId == max_course_id + StudyPathId (avoids collisions with course ids)
                    INSERT INTO "StudyProducts" ("Id","Kind","Name","Description","ThumbnailUrl","Category","LogoId","ShortDescription","Premium")
                    SELECT
                        max_course_id + p."Id",
                        2,
                        p."Name",
                        p."Description",
                        p."ThumbnailUrl",
                        p."Category",
                        p."LogoId",
                        p."ShortDescription",
                        p."Premium"
                    FROM "StudyPaths" p
                    WHERE p."StudyProductId" IS NULL;

                    UPDATE "StudyPaths"
                    SET "StudyProductId" = max_course_id + "Id"
                    WHERE "StudyProductId" IS NULL;

                    -- Ensure identity keeps generating ids above our highest backfilled value.
                    PERFORM setval(
                        pg_get_serial_sequence('"StudyProducts"', 'Id'),
                        (SELECT COALESCE(MAX("Id"), 0) FROM "StudyProducts")
                    );
                END $$;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "StudyProductId",
                table: "StudyPaths",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StudyProductId",
                table: "Courses",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPaths_StudyProductId",
                table: "StudyPaths",
                column: "StudyProductId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_StudyProductId",
                table: "Courses",
                column: "StudyProductId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_StudyProducts_StudyProductId",
                table: "Courses",
                column: "StudyProductId",
                principalTable: "StudyProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPaths_StudyProducts_StudyProductId",
                table: "StudyPaths",
                column: "StudyProductId",
                principalTable: "StudyProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_StudyProducts_StudyProductId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPaths_StudyProducts_StudyProductId",
                table: "StudyPaths");

            migrationBuilder.DropTable(
                name: "StudyProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPaths_StudyProductId",
                table: "StudyPaths");

            migrationBuilder.DropIndex(
                name: "IX_Courses_StudyProductId",
                table: "Courses");

            migrationBuilder.AlterColumn<int>(
                name: "StudyProductId",
                table: "StudyPaths",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "StudyProductId",
                table: "Courses",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.DropColumn(
                name: "StudyProductId",
                table: "StudyPaths");

            migrationBuilder.DropColumn(
                name: "StudyProductId",
                table: "Courses");
        }
    }
}
