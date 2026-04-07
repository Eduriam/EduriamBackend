using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProductTphInheritance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Courses_CourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Courses_PrerequisiteCourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseTags_Courses_CourseId",
                table: "CourseTags");

            migrationBuilder.DropForeignKey(
                name: "FK_Chapters_Courses_CourseId",
                table: "Chapters");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathCourses_Courses_CourseId",
                table: "StudyPathCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathCourses_StudyPaths_StudyPathId",
                table: "StudyPathCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Courses_CourseId",
                table: "UserProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_StudyPaths_StudyPathId",
                table: "UserProducts");

            // Remap all foreign keys that currently point to Courses/StudyPaths (old surrogate ids)
            // to point to Products (the shared TPH id) via Courses.ProductId / StudyPaths.ProductId.
            migrationBuilder.Sql("""
                UPDATE "Chapters" ch
                SET "CourseId" = c."ProductId"
                FROM "Courses" c
                WHERE ch."CourseId" = c."Id";

                UPDATE "CourseTags" ct
                SET "CourseId" = c."ProductId"
                FROM "Courses" c
                WHERE ct."CourseId" = c."Id";

                UPDATE "CoursePrerequisites" cp
                SET "CourseId" = c."ProductId"
                FROM "Courses" c
                WHERE cp."CourseId" = c."Id";

                UPDATE "CoursePrerequisites" cp
                SET "PrerequisiteCourseId" = c."ProductId"
                FROM "Courses" c
                WHERE cp."PrerequisiteCourseId" = c."Id";

                UPDATE "StudyPathCourses" spc
                SET "CourseId" = c."ProductId"
                FROM "Courses" c
                WHERE spc."CourseId" = c."Id";

                UPDATE "StudyPathCourses" spc
                SET "StudyPathId" = sp."ProductId"
                FROM "StudyPaths" sp
                WHERE spc."StudyPathId" = sp."Id";

                UPDATE "UserProducts" up
                SET "CourseId" = c."ProductId"
                FROM "Courses" c
                WHERE up."CourseId" = c."Id";

                UPDATE "UserProducts" up
                SET "StudyPathId" = sp."ProductId"
                FROM "StudyPaths" sp
                WHERE up."StudyPathId" = sp."Id";

                UPDATE "UserProducts" up
                SET "ProductId" = sp."ProductId"
                FROM "StudyPaths" sp
                WHERE up."StudyPathId" = sp."ProductId" AND up."ProductId" = 0;
                """);

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "StudyPaths");

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Products_CourseId",
                table: "CoursePrerequisites",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Products_PrerequisiteCourseId",
                table: "CoursePrerequisites",
                column: "PrerequisiteCourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTags_Products_CourseId",
                table: "CourseTags",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Chapters_Products_CourseId",
                table: "Chapters",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathCourses_Products_CourseId",
                table: "StudyPathCourses",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathCourses_Products_StudyPathId",
                table: "StudyPathCourses",
                column: "StudyPathId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Products_CourseId",
                table: "UserProducts",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Products_StudyPathId",
                table: "UserProducts",
                column: "StudyPathId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Products_CourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Products_PrerequisiteCourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseTags_Products_CourseId",
                table: "CourseTags");

            migrationBuilder.DropForeignKey(
                name: "FK_Chapters_Products_CourseId",
                table: "Chapters");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathCourses_Products_CourseId",
                table: "StudyPathCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathCourses_Products_StudyPathId",
                table: "StudyPathCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Products_CourseId",
                table: "UserProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Products_StudyPathId",
                table: "UserProducts");

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudyPaths",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyPaths", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyPaths_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_ProductId",
                table: "Courses",
                column: "ProductId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPaths_ProductId",
                table: "StudyPaths",
                column: "ProductId",
                unique: true);

            // Recreate surrogate rows for Courses/StudyPaths so FKs can point to them again.
            // We use Id == ProductId to keep references stable for rollback scenarios.
            migrationBuilder.Sql("""
                INSERT INTO "Courses" ("Id", "ProductId")
                OVERRIDING SYSTEM VALUE
                SELECT p."Id", p."Id"
                FROM "Products" p
                WHERE p."Type" = 1;

                INSERT INTO "StudyPaths" ("Id", "ProductId")
                OVERRIDING SYSTEM VALUE
                SELECT p."Id", p."Id"
                FROM "Products" p
                WHERE p."Type" = 2;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Courses_CourseId",
                table: "CoursePrerequisites",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursePrerequisites_Courses_PrerequisiteCourseId",
                table: "CoursePrerequisites",
                column: "PrerequisiteCourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTags_Courses_CourseId",
                table: "CourseTags",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Chapters_Courses_CourseId",
                table: "Chapters",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathCourses_Courses_CourseId",
                table: "StudyPathCourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathCourses_StudyPaths_StudyPathId",
                table: "StudyPathCourses",
                column: "StudyPathId",
                principalTable: "StudyPaths",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Courses_CourseId",
                table: "UserProducts",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_StudyPaths_StudyPathId",
                table: "UserProducts",
                column: "StudyPathId",
                principalTable: "StudyPaths",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
