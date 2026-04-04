using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameLastFreeTrialNoticeAtToLastFreeTrialOfferAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastFreeTrialNoticeAt",
                table: "AspNetUsers",
                newName: "LastFreeTrialOfferAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastFreeTrialOfferAt",
                table: "AspNetUsers",
                newName: "LastFreeTrialNoticeAt");
        }
    }
}
