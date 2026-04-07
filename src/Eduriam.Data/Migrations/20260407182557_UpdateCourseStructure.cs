using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCourseStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrerequisites_Products_CourseId",
                table: "ProductPrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrerequisites_Products_PrerequisiteCourseId",
                table: "ProductPrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathProducts_Products_CourseId",
                table: "StudyPathProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathProducts_Products_StudyPathId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_CourseId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_StudyPathId_CourseId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_StudyPathId_Order",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrerequisites_CourseId_PrerequisiteCourseId",
                table: "ProductPrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrerequisites_PrerequisiteCourseId",
                table: "ProductPrerequisites");

            migrationBuilder.RenameColumn(
                name: "StudyPathId",
                table: "StudyPathProducts",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "StudyPathProducts",
                newName: "ParentProductId");

            migrationBuilder.RenameColumn(
                name: "PrerequisiteCourseId",
                table: "ProductPrerequisites",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "ProductPrerequisites",
                newName: "PrerequisiteProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_ParentProductId_Order",
                table: "StudyPathProducts",
                columns: new[] { "ParentProductId", "Order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_ParentProductId_ProductId",
                table: "StudyPathProducts",
                columns: new[] { "ParentProductId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_ProductId",
                table: "StudyPathProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_PrerequisiteProductId",
                table: "ProductPrerequisites",
                column: "PrerequisiteProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_ProductId_PrerequisiteProductId",
                table: "ProductPrerequisites",
                columns: new[] { "ProductId", "PrerequisiteProductId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrerequisites_Products_PrerequisiteProductId",
                table: "ProductPrerequisites",
                column: "PrerequisiteProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrerequisites_Products_ProductId",
                table: "ProductPrerequisites",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathProducts_Products_ParentProductId",
                table: "StudyPathProducts",
                column: "ParentProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathProducts_Products_ProductId",
                table: "StudyPathProducts",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrerequisites_Products_PrerequisiteProductId",
                table: "ProductPrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrerequisites_Products_ProductId",
                table: "ProductPrerequisites");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathProducts_Products_ParentProductId",
                table: "StudyPathProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyPathProducts_Products_ProductId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_ParentProductId_Order",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_ParentProductId_ProductId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_StudyPathProducts_ProductId",
                table: "StudyPathProducts");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrerequisites_PrerequisiteProductId",
                table: "ProductPrerequisites");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrerequisites_ProductId_PrerequisiteProductId",
                table: "ProductPrerequisites");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "StudyPathProducts",
                newName: "StudyPathId");

            migrationBuilder.RenameColumn(
                name: "ParentProductId",
                table: "StudyPathProducts",
                newName: "CourseId");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "ProductPrerequisites",
                newName: "PrerequisiteCourseId");

            migrationBuilder.RenameColumn(
                name: "PrerequisiteProductId",
                table: "ProductPrerequisites",
                newName: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_CourseId",
                table: "StudyPathProducts",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_StudyPathId_CourseId",
                table: "StudyPathProducts",
                columns: new[] { "StudyPathId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_StudyPathId_Order",
                table: "StudyPathProducts",
                columns: new[] { "StudyPathId", "Order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_CourseId_PrerequisiteCourseId",
                table: "ProductPrerequisites",
                columns: new[] { "CourseId", "PrerequisiteCourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_PrerequisiteCourseId",
                table: "ProductPrerequisites",
                column: "PrerequisiteCourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrerequisites_Products_CourseId",
                table: "ProductPrerequisites",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrerequisites_Products_PrerequisiteCourseId",
                table: "ProductPrerequisites",
                column: "PrerequisiteCourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathProducts_Products_CourseId",
                table: "StudyPathProducts",
                column: "CourseId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyPathProducts_Products_StudyPathId",
                table: "StudyPathProducts",
                column: "StudyPathId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
