using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameCoursePreferencesToProductPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "CoursePreferences",
                newName: "ProductPreferences");

            migrationBuilder.RenameIndex(
                name: "IX_CoursePreferences_PreferenceId",
                table: "ProductPreferences",
                newName: "IX_ProductPreferences_PreferenceId");

            migrationBuilder.Sql(
                """ALTER TABLE "ProductPreferences" RENAME CONSTRAINT "PK_CoursePreferences" TO "PK_ProductPreferences";""");

            migrationBuilder.Sql(
                """ALTER TABLE "ProductPreferences" RENAME CONSTRAINT "FK_CoursePreferences_Preferences_PreferenceId" TO "FK_ProductPreferences_Preferences_PreferenceId";""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """ALTER TABLE "ProductPreferences" RENAME CONSTRAINT "FK_ProductPreferences_Preferences_PreferenceId" TO "FK_CoursePreferences_Preferences_PreferenceId";""");

            migrationBuilder.Sql(
                """ALTER TABLE "ProductPreferences" RENAME CONSTRAINT "PK_ProductPreferences" TO "PK_CoursePreferences";""");

            migrationBuilder.RenameIndex(
                name: "IX_ProductPreferences_PreferenceId",
                table: "ProductPreferences",
                newName: "IX_CoursePreferences_PreferenceId");

            migrationBuilder.RenameTable(
                name: "ProductPreferences",
                newName: "CoursePreferences");
        }
    }
}
