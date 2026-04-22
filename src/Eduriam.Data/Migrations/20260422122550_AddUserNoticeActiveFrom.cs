using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserNoticeActiveFrom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActiveFrom",
                schema: "eduriam",
                table: "UserNotices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "eduriam"."UserNotices"
                SET "ActiveFrom" = "CreatedAt"
                WHERE "ActiveFrom" IS NULL
                """);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActiveFrom",
                schema: "eduriam",
                table: "UserNotices",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActiveFrom",
                schema: "eduriam",
                table: "UserNotices");
        }
    }
}
