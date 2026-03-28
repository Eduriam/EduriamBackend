using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSubscriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CurrentPeriodEnd",
                table: "Subscription",
                newName: "PeriodStart");

            migrationBuilder.AddColumn<DateTime>(
                name: "BoughtAt",
                table: "Subscription",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodEnd",
                table: "Subscription",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DailyGoal",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BoughtAt",
                table: "Subscription");

            migrationBuilder.DropColumn(
                name: "PeriodEnd",
                table: "Subscription");

            migrationBuilder.DropColumn(
                name: "DailyGoal",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "PeriodStart",
                table: "Subscription",
                newName: "CurrentPeriodEnd");
        }
    }
}
