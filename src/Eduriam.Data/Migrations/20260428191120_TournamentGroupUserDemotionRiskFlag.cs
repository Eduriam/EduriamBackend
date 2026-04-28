using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class TournamentGroupUserDemotionRiskFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaguePushNotificationDeliveries",
                schema: "eduriam");

            migrationBuilder.AddColumn<bool>(
                name: "DemotionRiskNotificationSent",
                schema: "eduriam",
                table: "TournamentGroupUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DemotionRiskNotificationSent",
                schema: "eduriam",
                table: "TournamentGroupUsers");

            migrationBuilder.CreateTable(
                name: "LeaguePushNotificationDeliveries",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LeagueTournamentId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NotificationKind = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaguePushNotificationDeliveries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaguePushNotificationDeliveries_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaguePushNotificationDeliveries_LeagueTournaments_LeagueTo~",
                        column: x => x.LeagueTournamentId,
                        principalSchema: "eduriam",
                        principalTable: "LeagueTournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaguePushNotificationDeliveries_LeagueTournamentId",
                schema: "eduriam",
                table: "LeaguePushNotificationDeliveries",
                column: "LeagueTournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaguePushNotificationDeliveries_UserId_LeagueTournamentId_~",
                schema: "eduriam",
                table: "LeaguePushNotificationDeliveries",
                columns: new[] { "UserId", "LeagueTournamentId", "NotificationKind" },
                unique: true);
        }
    }
}
