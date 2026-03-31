using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserCourseCompletedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "UserCourses",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "UserCourses");
        }
    }
}
