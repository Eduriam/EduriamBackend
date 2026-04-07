using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyUserProductToProductOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Products_CourseId",
                table: "UserProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Products_StudyPathId",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_CourseId",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_StudyPathId",
                table: "UserProducts");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "UserProducts");

            migrationBuilder.DropColumn(
                name: "StudyPathId",
                table: "UserProducts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "UserProducts",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudyPathId",
                table: "UserProducts",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_CourseId",
                table: "UserProducts",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_StudyPathId",
                table: "UserProducts",
                column: "StudyPathId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Products_CourseId",
                table: "UserProducts",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Products_StudyPathId",
                table: "UserProducts",
                column: "StudyPathId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
