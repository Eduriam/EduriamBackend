using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAchievementKeyAndThumbnail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Achievements_Key",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "ThumbnailUrl",
                table: "Achievements");

            migrationBuilder.CreateIndex(
                name: "IX_Achievements_Type",
                table: "Achievements",
                column: "Type",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Achievements_Type",
                table: "Achievements");

            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "Achievements",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailUrl",
                table: "Achievements",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "lesson-master", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "mastery-builder", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "course-explorer", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "streak-keeper", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "perfect-performer", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "supportive-friend", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "league-climber", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "rising-competitor", null });

            migrationBuilder.UpdateData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Key", "ThumbnailUrl" },
                values: new object[] { "league-legend", null });

            migrationBuilder.CreateIndex(
                name: "IX_Achievements_Key",
                table: "Achievements",
                column: "Key",
                unique: true);
        }
    }
}
