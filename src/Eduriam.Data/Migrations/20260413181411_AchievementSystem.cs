using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AchievementSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AchievedAt",
                table: "UserAchievements",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.Sql("""UPDATE "UserAchievements" SET "AchievedAt" = "UnlockedAt";""");

            migrationBuilder.DropColumn(
                name: "UnlockedAt",
                table: "UserAchievements");

            migrationBuilder.AddColumn<int>(
                name: "CurrentValue",
                table: "UserAchievements",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HighestAchievementLevelId",
                table: "UserAchievements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentLeague",
                table: "AspNetUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Achievements",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AchievementLevels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AchievementId = table.Column<int>(type: "integer", nullable: false),
                    Goal = table.Column<int>(type: "integer", nullable: false),
                    LevelOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AchievementLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AchievementLevels_Achievements_AchievementId",
                        column: x => x.AchievementId,
                        principalTable: "Achievements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Achievements",
                columns: new[] { "Id", "Description", "Key", "Name", "ThumbnailUrl", "Type" },
                values: new object[,]
                {
                    { 1, "Complete lessons to reach each tier.", "lesson-master", "Lesson Master", null, 0 },
                    { 2, "Complete reviews to reach each tier.", "mastery-builder", "Mastery Builder", null, 1 },
                    { 3, "Finish courses to reach each tier.", "course-explorer", "Course Explorer", null, 2 },
                    { 4, "Maintain your daily streak to reach each tier.", "streak-keeper", "Streak Keeper", null, 3 },
                    { 5, "Complete lessons with a perfect score to reach each tier.", "perfect-performer", "Perfect Performer", null, 4 },
                    { 6, "Send reactions in the feed to reach each tier.", "supportive-friend", "Supportive Friend", null, 5 },
                    { 7, "Reach higher leagues from Iron to Mythic.", "league-climber", "League Climber", null, 6 },
                    { 8, "Finish 1st in any league.", "rising-competitor", "Rising Competitor", null, 7 },
                    { 9, "Finish 1st in the highest league.", "league-legend", "League Legend", null, 8 }
                });

            migrationBuilder.InsertData(
                table: "AchievementLevels",
                columns: new[] { "Id", "AchievementId", "Goal", "LevelOrder" },
                values: new object[,]
                {
                    { 1, 1, 10, 1 },
                    { 2, 1, 25, 2 },
                    { 3, 1, 50, 3 },
                    { 4, 1, 100, 4 },
                    { 5, 1, 250, 5 },
                    { 6, 1, 500, 6 },
                    { 7, 1, 1000, 7 },
                    { 8, 2, 1, 1 },
                    { 9, 2, 10, 2 },
                    { 10, 2, 25, 3 },
                    { 11, 2, 50, 4 },
                    { 12, 2, 100, 5 },
                    { 13, 2, 250, 6 },
                    { 14, 2, 500, 7 },
                    { 15, 2, 1000, 8 },
                    { 16, 3, 1, 1 },
                    { 17, 3, 3, 2 },
                    { 18, 3, 5, 3 },
                    { 19, 3, 10, 4 },
                    { 20, 4, 3, 1 },
                    { 21, 4, 7, 2 },
                    { 22, 4, 14, 3 },
                    { 23, 4, 30, 4 },
                    { 24, 4, 50, 5 },
                    { 25, 4, 100, 6 },
                    { 26, 4, 180, 7 },
                    { 27, 4, 365, 8 },
                    { 28, 4, 730, 9 },
                    { 29, 4, 1000, 10 },
                    { 30, 5, 1, 1 },
                    { 31, 5, 3, 2 },
                    { 32, 5, 10, 3 },
                    { 33, 5, 25, 4 },
                    { 34, 5, 50, 5 },
                    { 35, 5, 100, 6 },
                    { 36, 5, 250, 7 },
                    { 37, 6, 1, 1 },
                    { 38, 6, 5, 2 },
                    { 39, 6, 20, 3 },
                    { 40, 6, 50, 4 },
                    { 41, 6, 100, 5 },
                    { 42, 7, 0, 1 },
                    { 43, 7, 1, 2 },
                    { 44, 7, 2, 3 },
                    { 45, 7, 3, 4 },
                    { 46, 7, 4, 5 },
                    { 47, 7, 5, 6 },
                    { 48, 7, 6, 7 },
                    { 49, 7, 7, 8 },
                    { 50, 7, 8, 9 },
                    { 51, 7, 9, 10 },
                    { 52, 8, 1, 1 },
                    { 53, 9, 1, 1 }
                });

            migrationBuilder.Sql(
                """
                UPDATE "UserAchievements" ua
                SET "HighestAchievementLevelId" = mx."Id",
                    "CurrentValue" = mx."Goal"
                FROM (
                    SELECT DISTINCT ON ("AchievementId") "AchievementId", "Id", "Goal"
                    FROM "AchievementLevels"
                    ORDER BY "AchievementId", "LevelOrder" DESC
                ) mx
                WHERE ua."AchievementId" = mx."AchievementId"
                  AND ua."AchievedAt" IS NOT NULL
                  AND ua."HighestAchievementLevelId" IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_UserAchievements_HighestAchievementLevelId",
                table: "UserAchievements",
                column: "HighestAchievementLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_AchievementLevels_AchievementId_LevelOrder",
                table: "AchievementLevels",
                columns: new[] { "AchievementId", "LevelOrder" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAchievements_AchievementLevels_HighestAchievementLevelId",
                table: "UserAchievements",
                column: "HighestAchievementLevelId",
                principalTable: "AchievementLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserAchievements_AchievementLevels_HighestAchievementLevelId",
                table: "UserAchievements");

            migrationBuilder.DropTable(
                name: "AchievementLevels");

            migrationBuilder.DropIndex(
                name: "IX_UserAchievements_HighestAchievementLevelId",
                table: "UserAchievements");

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Achievements",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "AchievedAt",
                table: "UserAchievements");

            migrationBuilder.DropColumn(
                name: "CurrentValue",
                table: "UserAchievements");

            migrationBuilder.DropColumn(
                name: "HighestAchievementLevelId",
                table: "UserAchievements");

            migrationBuilder.DropColumn(
                name: "CurrentLeague",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Achievements");

            migrationBuilder.AddColumn<DateTime>(
                name: "UnlockedAt",
                table: "UserAchievements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
