using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoursePreferences_AreaOfInterest",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoursePreferences_CodingExperience",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoursePreferences_UserGoal",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationPreferences_DailyPractice",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationPreferences_FriendActivity",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationPreferences_LeaderboardStatus",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationPreferences_NewFollower",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NotificationPreferences_StreakFreezeUsed",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ThemeMode",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoursePreferences_AreaOfInterest",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CoursePreferences_CodingExperience",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CoursePreferences_UserGoal",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NotificationPreferences_DailyPractice",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NotificationPreferences_FriendActivity",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NotificationPreferences_LeaderboardStatus",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NotificationPreferences_NewFollower",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NotificationPreferences_StreakFreezeUsed",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ThemeMode",
                table: "AspNetUsers");
        }
    }
}
