using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class CoursePreferencesEnumsAsInts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserGoal",
                table: "CoursePreferences");

            migrationBuilder.DropColumn(
                name: "CodingExperience",
                table: "CoursePreferences");

            migrationBuilder.DropColumn(
                name: "AreaOfInterest",
                table: "CoursePreferences");

            migrationBuilder.AddColumn<int>(
                name: "UserGoal",
                table: "CoursePreferences",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CodingExperience",
                table: "CoursePreferences",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AreaOfInterest",
                table: "CoursePreferences",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserGoal",
                table: "CoursePreferences");

            migrationBuilder.DropColumn(
                name: "CodingExperience",
                table: "CoursePreferences");

            migrationBuilder.DropColumn(
                name: "AreaOfInterest",
                table: "CoursePreferences");

            migrationBuilder.AddColumn<string>(
                name: "UserGoal",
                table: "CoursePreferences",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodingExperience",
                table: "CoursePreferences",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AreaOfInterest",
                table: "CoursePreferences",
                type: "text",
                nullable: true);
        }
    }
}
