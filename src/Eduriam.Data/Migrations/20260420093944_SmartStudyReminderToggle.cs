using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class SmartStudyReminderToggle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudyReminderMinutesBefore",
                table: "NotificationPreferences");

            migrationBuilder.AddColumn<bool>(
                name: "SmartStudyReminderEnabled",
                table: "NotificationPreferences",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SmartStudyReminderEnabled",
                table: "NotificationPreferences");

            migrationBuilder.AddColumn<int>(
                name: "StudyReminderMinutesBefore",
                table: "NotificationPreferences",
                type: "integer",
                nullable: true);
        }
    }
}
