using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class StreakTimezoneAndLocalActivityDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "LastStreakLocalActivityDate",
                table: "AspNetUsers",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StreakTimeZoneId",
                table: "AspNetUsers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE "AspNetUsers"
                SET "LastStreakLocalActivityDate" = ("LastSessionDate" AT TIME ZONE 'UTC')::date
                WHERE "LastSessionDate" IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "LastSessionDate",
                table: "AspNetUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastSessionDate",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE "AspNetUsers"
                SET "LastSessionDate" = ("LastStreakLocalActivityDate"::timestamp AT TIME ZONE 'UTC')
                WHERE "LastStreakLocalActivityDate" IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "LastStreakLocalActivityDate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "StreakTimeZoneId",
                table: "AspNetUsers");
        }
    }
}
