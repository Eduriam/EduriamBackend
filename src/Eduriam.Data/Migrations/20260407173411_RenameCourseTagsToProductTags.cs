using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameCourseTagsToProductTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseTags_Products_CourseId",
                table: "CourseTags");

            migrationBuilder.DropIndex(
                name: "IX_CourseTags_CourseId_Dimension_Value",
                table: "CourseTags");

            migrationBuilder.RenameTable(
                name: "CourseTags",
                newName: "ProductTags");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "ProductTags",
                newName: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTags_ProductId_Dimension_Value",
                table: "ProductTags",
                columns: new[] { "ProductId", "Dimension", "Value" },
                unique: true);

            migrationBuilder.Sql(
                """ALTER TABLE "ProductTags" RENAME CONSTRAINT "PK_CourseTags" TO "PK_ProductTags";""");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductTags_Products_ProductId",
                table: "ProductTags",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductTags_Products_ProductId",
                table: "ProductTags");

            migrationBuilder.DropIndex(
                name: "IX_ProductTags_ProductId_Dimension_Value",
                table: "ProductTags");

            migrationBuilder.Sql(
                """ALTER TABLE "ProductTags" RENAME CONSTRAINT "PK_ProductTags" TO "PK_CourseTags";""");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "ProductTags",
                newName: "CourseId");

            migrationBuilder.RenameTable(
                name: "ProductTags",
                newName: "CourseTags");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTags_CourseId_Dimension_Value",
                table: "CourseTags",
                columns: new[] { "CourseId", "Dimension", "Value" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTags_Products_CourseId",
                table: "CourseTags",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
