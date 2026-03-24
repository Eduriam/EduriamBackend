using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAvatar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Avatars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    SkinColor = table.Column<int>(type: "integer", nullable: true),
                    Eyes = table.Column<int>(type: "integer", nullable: true),
                    EyeColor = table.Column<int>(type: "integer", nullable: true),
                    Expression = table.Column<int>(type: "integer", nullable: true),
                    Hair = table.Column<int>(type: "integer", nullable: true),
                    HairColor = table.Column<int>(type: "integer", nullable: true),
                    Accessories = table.Column<int>(type: "integer", nullable: true),
                    GlassesColor = table.Column<int>(type: "integer", nullable: true),
                    Beard = table.Column<int>(type: "integer", nullable: true),
                    BeardColor = table.Column<int>(type: "integer", nullable: true),
                    Headwear = table.Column<int>(type: "integer", nullable: true),
                    Clothing = table.Column<int>(type: "integer", nullable: true),
                    BackgroundColor = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avatars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Avatars_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Avatars_UserId",
                table: "Avatars",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Avatars");
        }
    }
}
