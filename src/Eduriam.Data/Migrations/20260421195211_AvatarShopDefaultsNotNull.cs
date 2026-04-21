using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AvatarShopDefaultsNotNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Shop defaults (see ShopAvatarDefaults / frontend DEFAULT_SHOP_AVATAR).
            migrationBuilder.Sql("""
                INSERT INTO eduriam."Avatars" ("UserId", "SkinColor", "Eyes", "EyeColor", "Expression", "Hair", "HairColor", "Accessories", "GlassesColor", "Beard", "BeardColor", "Headwear", "Clothing", "BackgroundColor")
                SELECT u."Id", 0, 0, 0, 0, 0, 1, 1, 0, 2, 1, 2, 0, 0
                FROM eduriam."AspNetUsers" u
                WHERE NOT EXISTS (SELECT 1 FROM eduriam."Avatars" a WHERE a."UserId" = u."Id");

                UPDATE eduriam."Avatars" SET
                    "SkinColor" = COALESCE("SkinColor", 0),
                    "Eyes" = COALESCE("Eyes", 0),
                    "EyeColor" = COALESCE("EyeColor", 0),
                    "Expression" = COALESCE("Expression", 0),
                    "Hair" = COALESCE("Hair", 0),
                    "HairColor" = COALESCE("HairColor", 1),
                    "Accessories" = COALESCE("Accessories", 1),
                    "GlassesColor" = COALESCE("GlassesColor", 0),
                    "Beard" = COALESCE("Beard", 2),
                    "BeardColor" = COALESCE("BeardColor", 1),
                    "Headwear" = COALESCE("Headwear", 2),
                    "Clothing" = COALESCE("Clothing", 0),
                    "BackgroundColor" = COALESCE("BackgroundColor", 0);
                """);

            migrationBuilder.AlterColumn<int>(
                name: "SkinColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Headwear",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HairColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Hair",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GlassesColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Eyes",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EyeColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Expression",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Clothing",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BeardColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Beard",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BackgroundColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Accessories",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SkinColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Headwear",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "HairColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Hair",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "GlassesColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Eyes",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "EyeColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Expression",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Clothing",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "BeardColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Beard",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "BackgroundColor",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "Accessories",
                schema: "eduriam",
                table: "Avatars",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
