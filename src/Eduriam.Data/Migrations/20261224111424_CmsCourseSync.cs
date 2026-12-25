using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class CmsCourseSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CmsArchived",
                schema: "eduriam",
                table: "StudyBlocks",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CmsKey",
                schema: "eduriam",
                table: "StudyBlocks",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CmsArchived",
                schema: "eduriam",
                table: "Sections",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CmsId",
                schema: "eduriam",
                table: "Sections",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CmsCourseId",
                schema: "eduriam",
                table: "Products",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CmsRevision",
                schema: "eduriam",
                table: "Products",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CmsArchived",
                schema: "eduriam",
                table: "Lessons",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CmsId",
                schema: "eduriam",
                table: "Lessons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CmsGroupOrder",
                schema: "eduriam",
                table: "LessonAtoms",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CmsArchived",
                schema: "eduriam",
                table: "Chapters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CmsId",
                schema: "eduriam",
                table: "Chapters",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CmsAtomId",
                schema: "eduriam",
                table: "Atoms",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CmsCourseId",
                schema: "eduriam",
                table: "Atoms",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CmsCourseId",
                schema: "eduriam",
                table: "Products",
                column: "CmsCourseId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Atoms_CmsCourseId_CmsAtomId",
                schema: "eduriam",
                table: "Atoms",
                columns: new[] { "CmsCourseId", "CmsAtomId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_CmsCourseId",
                schema: "eduriam",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Atoms_CmsCourseId_CmsAtomId",
                schema: "eduriam",
                table: "Atoms");

            migrationBuilder.DropColumn(
                name: "CmsArchived",
                schema: "eduriam",
                table: "StudyBlocks");

            migrationBuilder.DropColumn(
                name: "CmsKey",
                schema: "eduriam",
                table: "StudyBlocks");

            migrationBuilder.DropColumn(
                name: "CmsArchived",
                schema: "eduriam",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "CmsId",
                schema: "eduriam",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "CmsCourseId",
                schema: "eduriam",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CmsRevision",
                schema: "eduriam",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CmsArchived",
                schema: "eduriam",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "CmsId",
                schema: "eduriam",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "CmsGroupOrder",
                schema: "eduriam",
                table: "LessonAtoms");

            migrationBuilder.DropColumn(
                name: "CmsArchived",
                schema: "eduriam",
                table: "Chapters");

            migrationBuilder.DropColumn(
                name: "CmsId",
                schema: "eduriam",
                table: "Chapters");

            migrationBuilder.DropColumn(
                name: "CmsAtomId",
                schema: "eduriam",
                table: "Atoms");

            migrationBuilder.DropColumn(
                name: "CmsCourseId",
                schema: "eduriam",
                table: "Atoms");
        }
    }
}
