using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AvatarCosmeticsSeedAndDefaults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "ShopItems",
                columns: new[] { "Id", "ImageJson", "MaxPurchasesPerUser", "Name", "Price", "RequiredAchievementId", "Type" },
                values: new object[,]
                {
                    { 1001, "{\r\n  \"id\": \"avatar-eyes-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"eyes\": 0\r\n  }\r\n}", 1, "Oči 1", 0m, null, 1 },
                    { 1002, "{\r\n  \"id\": \"avatar-eyes-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"eyes\": 1\r\n  }\r\n}", 1, "Oči 2", 300m, null, 1 },
                    { 1003, "{\r\n  \"id\": \"avatar-expression-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"expression\": 0\r\n  }\r\n}", 1, "Výraz 1", 0m, null, 1 },
                    { 1004, "{\r\n  \"id\": \"avatar-expression-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"expression\": 1\r\n  }\r\n}", 1, "Výraz 2", 300m, null, 1 },
                    { 1005, "{\r\n  \"id\": \"avatar-hair-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"hair\": 0\r\n  }\r\n}", 1, "Účes 1", 0m, null, 1 },
                    { 1006, "{\r\n  \"id\": \"avatar-hair-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"hair\": 1\r\n  }\r\n}", 1, "Účes 2", 300m, null, 1 },
                    { 1007, "{\r\n  \"id\": \"avatar-hair-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"hair\": 2\r\n  }\r\n}", 1, "Žádné", 0m, null, 1 },
                    { 1008, "{\r\n  \"id\": \"avatar-accessories-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"accessories\": 0\r\n  }\r\n}", 1, "Brýle 1", 0m, null, 1 },
                    { 1009, "{\r\n  \"id\": \"avatar-accessories-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"accessories\": 1\r\n  }\r\n}", 1, "Žádné", 0m, null, 1 },
                    { 1010, "{\r\n  \"id\": \"avatar-beard-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"beard\": 0\r\n  }\r\n}", 1, "Vousy 1", 0m, null, 1 },
                    { 1011, "{\r\n  \"id\": \"avatar-beard-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"beard\": 1\r\n  }\r\n}", 1, "Vousy 2", 300m, null, 1 },
                    { 1012, "{\r\n  \"id\": \"avatar-beard-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"beard\": 2\r\n  }\r\n}", 1, "Žádné", 0m, null, 1 },
                    { 1013, "{\r\n  \"id\": \"avatar-headwear-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"headwear\": 0\r\n  }\r\n}", 1, "Klobouk 1", 0m, null, 1 },
                    { 1014, "{\r\n  \"id\": \"avatar-headwear-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"headwear\": 1\r\n  }\r\n}", 1, "Klobouk 2", 600m, null, 1 },
                    { 1015, "{\r\n  \"id\": \"avatar-headwear-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"headwear\": 2\r\n  }\r\n}", 1, "Žádné", 0m, null, 1 },
                    { 1016, "{\r\n  \"id\": \"avatar-clothing-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"clothing\": 0\r\n  }\r\n}", 1, "Tričko 1", 0m, null, 1 },
                    { 1017, "{\r\n  \"id\": \"avatar-clothing-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"clothing\": 1\r\n  }\r\n}", 1, "Tričko 2", 300m, null, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1017);
        }
    }
}
