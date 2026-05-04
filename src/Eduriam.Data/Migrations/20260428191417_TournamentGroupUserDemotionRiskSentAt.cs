using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class TournamentGroupUserDemotionRiskSentAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DemotionRiskNotificationSent",
                schema: "eduriam",
                table: "TournamentGroupUsers");

            migrationBuilder.AddColumn<DateTime>(
                name: "DemotionRiskNotificationSentAt",
                schema: "eduriam",
                table: "TournamentGroupUsers",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DemotionRiskNotificationSentAt",
                schema: "eduriam",
                table: "TournamentGroupUsers");

            migrationBuilder.AddColumn<bool>(
                name: "DemotionRiskNotificationSent",
                schema: "eduriam",
                table: "TournamentGroupUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
