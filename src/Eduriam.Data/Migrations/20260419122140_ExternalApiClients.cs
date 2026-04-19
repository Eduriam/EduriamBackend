using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExternalApiClients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ExternalApiClient",
                table: "ExternalApiClient");

            migrationBuilder.RenameTable(
                name: "ExternalApiClient",
                newName: "ExternalApiClients");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExternalApiClients",
                table: "ExternalApiClients",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ExternalApiClients",
                table: "ExternalApiClients");

            migrationBuilder.RenameTable(
                name: "ExternalApiClients",
                newName: "ExternalApiClient");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExternalApiClient",
                table: "ExternalApiClient",
                column: "Id");
        }
    }
}
