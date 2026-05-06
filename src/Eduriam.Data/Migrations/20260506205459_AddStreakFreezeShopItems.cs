using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStreakFreezeShopItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "ShopItems",
                columns: new[] { "Id", "ImageJson", "MaxPurchasesPerUser", "Name", "Price", "RequiredAchievementId", "Type" },
                values: new object[] { 2001, "{\"id\":\"streak-freeze-1\",\"kind\":0,\"illustration\":{\"kind\":0}}", 2, "Streak freeze", 100m, null, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 2001);
        }
    }
}
