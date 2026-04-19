using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameCmsClientsToExternalApiClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "CmsClients",
                newName: "ExternalApiClient");

            migrationBuilder.Sql(
                """
                ALTER TABLE "ExternalApiClient" RENAME CONSTRAINT "PK_CmsClients" TO "PK_ExternalApiClient";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "ExternalApiClient" RENAME CONSTRAINT "PK_ExternalApiClient" TO "PK_CmsClients";
                """);

            migrationBuilder.RenameTable(
                name: "ExternalApiClient",
                newName: "CmsClients");
        }
    }
}
