using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserCoursesToUserProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserCourseId",
                table: "Certificates",
                newName: "UserProductId");

            migrationBuilder.RenameIndex(
                name: "IX_Certificates_UserCourseId",
                table: "Certificates",
                newName: "IX_Certificates_UserProductId");

            migrationBuilder.RenameTable(
                name: "UserCourses",
                newName: "UserProducts");

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "UserProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudyPathId",
                table: "UserProducts",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CourseId",
                table: "UserProducts",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.Sql("""
                UPDATE "UserProducts" up
                SET "ProductId" = c."ProductId"
                FROM "Courses" c
                WHERE up."CourseId" = c."Id";
                """);

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "UserProducts",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_ProductId",
                table: "UserProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_StudyPathId",
                table: "UserProducts",
                column: "StudyPathId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_UserId_ProductId",
                table: "UserProducts",
                columns: new[] { "UserId", "ProductId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_Products_ProductId",
                table: "UserProducts",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProducts_StudyPaths_StudyPathId",
                table: "UserProducts",
                column: "StudyPathId",
                principalTable: "StudyPaths",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_UserProducts_UserProductId",
                table: "Certificates",
                column: "UserProductId",
                principalTable: "UserProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_UserProducts_UserProductId",
                table: "Certificates");

            migrationBuilder.RenameColumn(
                name: "UserProductId",
                table: "Certificates",
                newName: "UserCourseId");

            migrationBuilder.RenameIndex(
                name: "IX_Certificates_UserProductId",
                table: "Certificates",
                newName: "IX_Certificates_UserCourseId");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_Products_ProductId",
                table: "UserProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProducts_StudyPaths_StudyPathId",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_ProductId",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_StudyPathId",
                table: "UserProducts");

            migrationBuilder.DropIndex(
                name: "IX_UserProducts_UserId_ProductId",
                table: "UserProducts");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "UserProducts");

            migrationBuilder.DropColumn(
                name: "StudyPathId",
                table: "UserProducts");

            migrationBuilder.AlterColumn<int>(
                name: "CourseId",
                table: "UserProducts",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.RenameTable(
                name: "UserProducts",
                newName: "UserCourses");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_UserCourses_UserCourseId",
                table: "Certificates",
                column: "UserCourseId",
                principalTable: "UserCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
