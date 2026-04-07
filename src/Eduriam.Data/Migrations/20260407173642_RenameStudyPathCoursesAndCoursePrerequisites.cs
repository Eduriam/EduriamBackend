using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameStudyPathCoursesAndCoursePrerequisites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Products_CourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursePrerequisites_Products_PrerequisiteCourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_CoursePrerequisites_CourseId_PrerequisiteCourseId",
                table: "CoursePrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_CoursePrerequisites_PrerequisiteCourseId",
                table: "CoursePrerequisites");

            migrationBuilder.RenameTable(
                name: "CoursePrerequisites",
                newName: "ProductPrerequisites");

            migrationBuilder.Sql(
                """ALTER TABLE "ProductPrerequisites" RENAME CONSTRAINT "PK_CoursePrerequisites" TO "PK_ProductPrerequisites";""");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_CourseId_PrerequisiteCourseId",
                table: "ProductPrerequisites",
                columns: new[] { "CourseId", "PrerequisiteCourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_PrerequisiteCourseId",
                table: "ProductPrerequisites",
                column: "PrerequisiteCourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrerequisites_Products_CourseId",
                table: "ProductPrerequisites",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrerequisites_Products_PrerequisiteCourseId",
                table: "ProductPrerequisites",
                column: "PrerequisiteCourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathCourses_Products_CourseId",
                table: "StudyPathCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathCourses_Products_StudyPathId",
                table: "StudyPathCourses");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathCourses_CourseId",
                table: "StudyPathCourses");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathCourses_StudyPathId_CourseId",
                table: "StudyPathCourses");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathCourses_StudyPathId_Order",
                table: "StudyPathCourses");

            migrationBuilder.RenameTable(
                name: "StudyPathCourses",
                newName: "StudyPathProducts");

            migrationBuilder.Sql(
                """ALTER TABLE "StudyPathProducts" RENAME CONSTRAINT "PK_StudyPathCourses" TO "PK_StudyPathProducts";""");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_CourseId",
                table: "StudyPathProducts",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_StudyPathId_CourseId",
                table: "StudyPathProducts",
                columns: new[] { "StudyPathId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_StudyPathId_Order",
                table: "StudyPathProducts",
                columns: new[] { "StudyPathId", "Order" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathProducts_Products_CourseId",
                table: "StudyPathProducts",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathProducts_Products_StudyPathId",
                table: "StudyPathProducts",
                column: "StudyPathId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrerequisites_Products_CourseId",
                table: "ProductPrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrerequisites_Products_PrerequisiteCourseId",
                table: "ProductPrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrerequisites_CourseId_PrerequisiteCourseId",
                table: "ProductPrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrerequisites_PrerequisiteCourseId",
                table: "ProductPrerequisites");

            migrationBuilder.Sql(
                """ALTER TABLE "ProductPrerequisites" RENAME CONSTRAINT "PK_ProductPrerequisites" TO "PK_CoursePrerequisites";""");

            migrationBuilder.RenameTable(
                name: "ProductPrerequisites",
                newName: "CoursePrerequisites");

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_CourseId_PrerequisiteCourseId",
                table: "CoursePrerequisites",
                columns: new[] { "CourseId", "PrerequisiteCourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_PrerequisiteCourseId",
                table: "CoursePrerequisites",
                column: "PrerequisiteCourseId");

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

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathProducts_Products_CourseId",
                table: "StudyPathProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathProducts_Products_StudyPathId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_CourseId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_StudyPathId_CourseId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_StudyPathId_Order",
                table: "StudyPathProducts");

            migrationBuilder.Sql(
                """ALTER TABLE "StudyPathProducts" RENAME CONSTRAINT "PK_StudyPathProducts" TO "PK_StudyPathCourses";""");

            migrationBuilder.RenameTable(
                name: "StudyPathProducts",
                newName: "StudyPathCourses");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathCourses_CourseId",
                table: "StudyPathCourses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathCourses_StudyPathId_CourseId",
                table: "StudyPathCourses",
                columns: new[] { "StudyPathId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathCourses_StudyPathId_Order",
                table: "StudyPathCourses",
                columns: new[] { "StudyPathId", "Order" },
                unique: true);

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
        }
    }
}
