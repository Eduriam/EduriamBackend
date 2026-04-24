using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class ShopItemImageJsonSeedSerialization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1001,
                column: "ImageJson",
                value: "{\"id\":\"avatar-eyes-1\",\"kind\":1,\"avatar\":{\"eyes\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1002,
                column: "ImageJson",
                value: "{\"id\":\"avatar-eyes-2\",\"kind\":1,\"avatar\":{\"eyes\":1}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1003,
                column: "ImageJson",
                value: "{\"id\":\"avatar-expression-1\",\"kind\":1,\"avatar\":{\"expression\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1004,
                column: "ImageJson",
                value: "{\"id\":\"avatar-expression-2\",\"kind\":1,\"avatar\":{\"expression\":1}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1005,
                column: "ImageJson",
                value: "{\"id\":\"avatar-hair-1\",\"kind\":1,\"avatar\":{\"hair\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1006,
                column: "ImageJson",
                value: "{\"id\":\"avatar-hair-2\",\"kind\":1,\"avatar\":{\"hair\":1}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1007,
                column: "ImageJson",
                value: "{\"id\":\"avatar-hair-none\",\"kind\":1,\"avatar\":{\"hair\":2}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1008,
                column: "ImageJson",
                value: "{\"id\":\"avatar-accessories-1\",\"kind\":1,\"avatar\":{\"accessories\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1009,
                column: "ImageJson",
                value: "{\"id\":\"avatar-accessories-none\",\"kind\":1,\"avatar\":{\"accessories\":1}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1010,
                column: "ImageJson",
                value: "{\"id\":\"avatar-beard-1\",\"kind\":1,\"avatar\":{\"beard\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1011,
                column: "ImageJson",
                value: "{\"id\":\"avatar-beard-2\",\"kind\":1,\"avatar\":{\"beard\":1}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1012,
                column: "ImageJson",
                value: "{\"id\":\"avatar-beard-none\",\"kind\":1,\"avatar\":{\"beard\":2}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1013,
                column: "ImageJson",
                value: "{\"id\":\"avatar-headwear-1\",\"kind\":1,\"avatar\":{\"headwear\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1014,
                column: "ImageJson",
                value: "{\"id\":\"avatar-headwear-2\",\"kind\":1,\"avatar\":{\"headwear\":1}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1015,
                column: "ImageJson",
                value: "{\"id\":\"avatar-headwear-none\",\"kind\":1,\"avatar\":{\"headwear\":2}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1016,
                column: "ImageJson",
                value: "{\"id\":\"avatar-clothing-1\",\"kind\":1,\"avatar\":{\"clothing\":0}}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1017,
                column: "ImageJson",
                value: "{\"id\":\"avatar-clothing-2\",\"kind\":1,\"avatar\":{\"clothing\":1}}");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1001,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-eyes-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"eyes\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1002,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-eyes-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"eyes\": 1\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1003,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-expression-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"expression\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1004,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-expression-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"expression\": 1\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1005,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-hair-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"hair\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1006,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-hair-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"hair\": 1\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1007,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-hair-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"hair\": 2\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1008,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-accessories-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"accessories\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1009,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-accessories-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"accessories\": 1\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1010,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-beard-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"beard\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1011,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-beard-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"beard\": 1\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1012,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-beard-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"beard\": 2\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1013,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-headwear-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"headwear\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1014,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-headwear-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"headwear\": 1\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1015,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-headwear-none\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"headwear\": 2\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1016,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-clothing-1\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"clothing\": 0\r\n  }\r\n}");

            migrationBuilder.UpdateData(
                schema: "eduriam",
                table: "ShopItems",
                keyColumn: "Id",
                keyValue: 1017,
                column: "ImageJson",
                value: "{\r\n  \"id\": \"avatar-clothing-2\",\r\n  \"kind\": 1,\r\n  \"avatar\": {\r\n    \"clothing\": 1\r\n  }\r\n}");
        }
    }
}
