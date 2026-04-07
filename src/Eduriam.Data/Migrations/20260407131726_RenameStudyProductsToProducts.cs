using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameStudyProductsToProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_StudyProducts_StudyProductId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPaths_StudyProducts_StudyProductId",
                table: "StudyPaths");

            migrationBuilder.RenameColumn(
                name: "StudyProductId",
                table: "StudyPaths",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_StudyPaths_StudyProductId",
                table: "StudyPaths",
                newName: "IX_StudyPaths_ProductId");

            migrationBuilder.RenameColumn(
                name: "StudyProductId",
                table: "Courses",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_StudyProductId",
                table: "Courses",
                newName: "IX_Courses_ProductId");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudyProducts",
                table: "StudyProducts");

            migrationBuilder.RenameTable(
                name: "StudyProducts",
                newName: "Products");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Products_ProductId",
                table: "Courses",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPaths_Products_ProductId",
                table: "StudyPaths",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Products_ProductId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPaths_Products_ProductId",
                table: "StudyPaths");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "StudyPaths",
                newName: "StudyProductId");

            migrationBuilder.RenameIndex(
                name: "IX_StudyPaths_ProductId",
                table: "StudyPaths",
                newName: "IX_StudyPaths_StudyProductId");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "Courses",
                newName: "StudyProductId");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_ProductId",
                table: "Courses",
                newName: "IX_Courses_StudyProductId");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Products",
                table: "Products");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "StudyProducts");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudyProducts",
                table: "StudyProducts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_StudyProducts_StudyProductId",
                table: "Courses",
                column: "StudyProductId",
                principalTable: "StudyProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPaths_StudyProducts_StudyProductId",
                table: "StudyPaths",
                column: "StudyProductId",
                principalTable: "StudyProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
