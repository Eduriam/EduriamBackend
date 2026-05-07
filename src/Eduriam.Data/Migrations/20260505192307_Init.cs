using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "eduriam");

            migrationBuilder.CreateTable(
                name: "Achievements",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Achievements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GoogleId = table.Column<string>(type: "text", nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "text", nullable: true),
                    Streak = table.Column<int>(type: "integer", nullable: false),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    Energy = table.Column<int>(type: "integer", nullable: false),
                    EnergyResetAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StreakTimeZoneId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LastStreakLocalActivityDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CurrentLeague = table.Column<int>(type: "integer", nullable: true),
                    AccountInitialized = table.Column<bool>(type: "boolean", nullable: false),
                    DailyGoal = table.Column<int>(type: "integer", nullable: false),
                    LastFreeTrialOfferAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Atoms",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ObjectiveName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atoms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalApiClients",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClientId = table.Column<string>(type: "text", nullable: false),
                    ClientSecret = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalApiClients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chests",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MinValue = table.Column<int>(type: "integer", nullable: false),
                    MaxValue = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeagueTournaments",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    StartsAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeagueTournaments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LogoId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ShortDescription = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    Premium = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AchievementLevels",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AchievementId = table.Column<int>(type: "integer", nullable: false),
                    Goal = table.Column<int>(type: "integer", nullable: false),
                    LevelOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AchievementLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AchievementLevels_Achievements_AchievementId",
                        column: x => x.AchievementId,
                        principalSchema: "eduriam",
                        principalTable: "Achievements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShopItems",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    ImageJson = table.Column<string>(type: "jsonb", nullable: false),
                    RequiredAchievementId = table.Column<int>(type: "integer", nullable: true),
                    MaxPurchasesPerUser = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopItems_Achievements_RequiredAchievementId",
                        column: x => x.RequiredAchievementId,
                        principalSchema: "eduriam",
                        principalTable: "Achievements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "eduriam",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "eduriam",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    RoleId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "eduriam",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Avatars",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    SkinColor = table.Column<int>(type: "integer", nullable: false),
                    Eyes = table.Column<int>(type: "integer", nullable: false),
                    EyeColor = table.Column<int>(type: "integer", nullable: false),
                    Expression = table.Column<int>(type: "integer", nullable: false),
                    Hair = table.Column<int>(type: "integer", nullable: false),
                    HairColor = table.Column<int>(type: "integer", nullable: false),
                    Accessories = table.Column<int>(type: "integer", nullable: false),
                    GlassesColor = table.Column<int>(type: "integer", nullable: false),
                    Beard = table.Column<int>(type: "integer", nullable: false),
                    BeardColor = table.Column<int>(type: "integer", nullable: false),
                    Headwear = table.Column<int>(type: "integer", nullable: false),
                    Clothing = table.Column<int>(type: "integer", nullable: false),
                    BackgroundColor = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avatars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Avatars_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeedItems",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ActorUserId = table.Column<int>(type: "integer", nullable: false),
                    MessageType = table.Column<int>(type: "integer", nullable: false),
                    PayloadJson = table.Column<string>(type: "jsonb", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedItems_AspNetUsers_ActorUserId",
                        column: x => x.ActorUserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Following",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FollowerId = table.Column<int>(type: "integer", nullable: false),
                    FolloweeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Following", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Following_AspNetUsers_FolloweeId",
                        column: x => x.FolloweeId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Following_AspNetUsers_FollowerId",
                        column: x => x.FollowerId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LearningStatistics",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LearningStatistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LearningStatistics_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Preferences",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ThemeMode = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Preferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Preferences_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    ProblemTypeId = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ContextId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudyReminderDeliveries",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReminderType = table.Column<int>(type: "integer", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyReminderDeliveries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyReminderDeliveries_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudySessionStatistics",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SuccessRate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudySessionStatistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudySessionStatistics_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StripeCustomerId = table.Column<string>(type: "text", nullable: false),
                    StripeSubscriptionId = table.Column<string>(type: "text", nullable: false),
                    BoughtAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PeriodStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PeriodEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscriptions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserDeviceTokens",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastSeenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDeviceTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDeviceTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserNotices",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    PayloadJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActiveFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserNotices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserNotices_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRefreshTokens",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    RefreshToken = table.Column<string>(type: "text", nullable: false),
                    FamilyId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRefreshTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Exercises",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EstimatedTimeMs = table.Column<int>(type: "integer", nullable: false),
                    AtomId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exercises_Atoms_AtomId",
                        column: x => x.AtomId,
                        principalSchema: "eduriam",
                        principalTable: "Atoms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudyBlocks",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Mode = table.Column<int>(type: "integer", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: true),
                    Content = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                    AtomId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyBlocks_Atoms_AtomId",
                        column: x => x.AtomId,
                        principalSchema: "eduriam",
                        principalTable: "Atoms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserAtomProgress",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    AtomId = table.Column<int>(type: "integer", nullable: false),
                    Repetitions = table.Column<int>(type: "integer", nullable: false),
                    Interval = table.Column<int>(type: "integer", nullable: false),
                    DateToReview = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Easiness = table.Column<double>(type: "double precision", nullable: false),
                    ItemState = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAtomProgress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAtomProgress_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserAtomProgress_Atoms_AtomId",
                        column: x => x.AtomId,
                        principalSchema: "eduriam",
                        principalTable: "Atoms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TournamentGroups",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LeagueTournamentId = table.Column<int>(type: "integer", nullable: false),
                    Tier = table.Column<int>(type: "integer", nullable: false),
                    GroupIndex = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentGroups_LeagueTournaments_LeagueTournamentId",
                        column: x => x.LeagueTournamentId,
                        principalSchema: "eduriam",
                        principalTable: "LeagueTournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Chapters",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    CourseId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chapters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chapters_Products_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductPrerequisites",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    PrerequisiteProductId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPrerequisites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPrerequisites_Products_PrerequisiteProductId",
                        column: x => x.PrerequisiteProductId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductPrerequisites_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductTags",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    Dimension = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductTags_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudyPathProducts",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParentProductId = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyPathProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudyPathProducts_Products_ParentProductId",
                        column: x => x.ParentProductId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudyPathProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserProducts",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    StudyMode = table.Column<int>(type: "integer", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProducts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "eduriam",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserAchievements",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    AchievementId = table.Column<int>(type: "integer", nullable: false),
                    CurrentValue = table.Column<int>(type: "integer", nullable: false),
                    HighestAchievementLevelId = table.Column<int>(type: "integer", nullable: true),
                    AchievedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAchievements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAchievements_AchievementLevels_HighestAchievementLevelId",
                        column: x => x.HighestAchievementLevelId,
                        principalSchema: "eduriam",
                        principalTable: "AchievementLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_UserAchievements_Achievements_AchievementId",
                        column: x => x.AchievementId,
                        principalSchema: "eduriam",
                        principalTable: "Achievements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserAchievements_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserShopItems",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ShopItemId = table.Column<int>(type: "integer", nullable: false),
                    PurchasedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConsumedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserShopItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserShopItems_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserShopItems_ShopItems_ShopItemId",
                        column: x => x.ShopItemId,
                        principalSchema: "eduriam",
                        principalTable: "ShopItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeedItemReactions",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FeedItemId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ReactionType = table.Column<int>(type: "integer", nullable: false),
                    ReactedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedItemReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedItemReactions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeedItemReactions_FeedItems_FeedItemId",
                        column: x => x.FeedItemId,
                        principalSchema: "eduriam",
                        principalTable: "FeedItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeedItemSeens",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FeedItemId = table.Column<int>(type: "integer", nullable: false),
                    ViewerUserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedItemSeens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedItemSeens_AspNetUsers_ViewerUserId",
                        column: x => x.ViewerUserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeedItemSeens_FeedItems_FeedItemId",
                        column: x => x.FeedItemId,
                        principalSchema: "eduriam",
                        principalTable: "FeedItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotificationPreferences",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PreferenceId = table.Column<int>(type: "integer", nullable: false),
                    StreakFreezeUsed = table.Column<bool>(type: "boolean", nullable: false),
                    LeaderboardStatus = table.Column<bool>(type: "boolean", nullable: false),
                    NewFollower = table.Column<bool>(type: "boolean", nullable: false),
                    SmartStudyReminderEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    SmartStudyReminderSystemEnabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationPreferences_Preferences_PreferenceId",
                        column: x => x.PreferenceId,
                        principalSchema: "eduriam",
                        principalTable: "Preferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductPreferences",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PreferenceId = table.Column<int>(type: "integer", nullable: false),
                    CodingExperience = table.Column<int>(type: "integer", nullable: true),
                    AreaOfInterest = table.Column<int>(type: "integer", nullable: true),
                    UserGoal = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPreferences_Preferences_PreferenceId",
                        column: x => x.PreferenceId,
                        principalSchema: "eduriam",
                        principalTable: "Preferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportContexts",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReportId = table.Column<int>(type: "integer", nullable: false),
                    StudyBlockId = table.Column<int>(type: "integer", nullable: true),
                    Answer = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportContexts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportContexts_Reports_ReportId",
                        column: x => x.ReportId,
                        principalSchema: "eduriam",
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportContexts_StudyBlocks_StudyBlockId",
                        column: x => x.StudyBlockId,
                        principalSchema: "eduriam",
                        principalTable: "StudyBlocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TournamentGroupUsers",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LeagueTournamentId = table.Column<int>(type: "integer", nullable: false),
                    TournamentGroupId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    JoinedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    ResultRank = table.Column<int>(type: "integer", nullable: true),
                    DemotionRiskNotificationSentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentGroupUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentGroupUsers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TournamentGroupUsers_LeagueTournaments_LeagueTournamentId",
                        column: x => x.LeagueTournamentId,
                        principalSchema: "eduriam",
                        principalTable: "LeagueTournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TournamentGroupUsers_TournamentGroups_TournamentGroupId",
                        column: x => x.TournamentGroupId,
                        principalSchema: "eduriam",
                        principalTable: "TournamentGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sections",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    ChapterId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sections_Chapters_ChapterId",
                        column: x => x.ChapterId,
                        principalSchema: "eduriam",
                        principalTable: "Chapters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Certificates",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    UserProductId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Certificates_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Certificates_UserProducts_UserProductId",
                        column: x => x.UserProductId,
                        principalSchema: "eduriam",
                        principalTable: "UserProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lessons",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ThumbnailUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    SectionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lessons_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "eduriam",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LessonAtoms",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AtomId = table.Column<int>(type: "integer", nullable: false),
                    LessonId = table.Column<int>(type: "integer", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonAtoms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonAtoms_Atoms_AtomId",
                        column: x => x.AtomId,
                        principalSchema: "eduriam",
                        principalTable: "Atoms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LessonAtoms_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalSchema: "eduriam",
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserChests",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ChestId = table.Column<int>(type: "integer", nullable: false),
                    LessonId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false),
                    AwardedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OpenedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DoubledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserChests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserChests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserChests_Chests_ChestId",
                        column: x => x.ChestId,
                        principalSchema: "eduriam",
                        principalTable: "Chests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserChests_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalSchema: "eduriam",
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserLessons",
                schema: "eduriam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LessonId = table.Column<int>(type: "integer", nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLessons_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "eduriam",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserLessons_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalSchema: "eduriam",
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "Achievements",
                columns: new[] { "Id", "Description", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "Complete lessons to reach each tier.", "Lesson Master", 0 },
                    { 2, "Complete reviews to reach each tier.", "Mastery Builder", 1 },
                    { 3, "Finish courses to reach each tier.", "Course Explorer", 2 },
                    { 4, "Maintain your daily streak to reach each tier.", "Streak Keeper", 3 },
                    { 5, "Complete lessons with a perfect score to reach each tier.", "Perfect Performer", 4 },
                    { 6, "Send reactions in the feed to reach each tier.", "Supportive Friend", 5 },
                    { 7, "Reach higher leagues from Iron to Mythic.", "League Climber", 6 },
                    { 8, "Finish 1st in any league.", "Rising Competitor", 7 },
                    { 9, "Finish 1st in the highest league.", "League Legend", 8 }
                });

            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1, "79512724-002f-48dd-a350-e2c9da58c16e", "User", "USER" },
                    { 2, "b4c54af3-d853-4b4f-a1aa-edbb4b1c2a48", "PremiumUser", "PREMIUMUSER" },
                    { 3, "0445887c-fe78-447d-8543-cfab7c52be9b", "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "Chests",
                columns: new[] { "Id", "MaxValue", "MinValue", "Name" },
                values: new object[] { 1, 25, 10, "Basic chest" });

            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "ShopItems",
                columns: new[] { "Id", "ImageJson", "MaxPurchasesPerUser", "Name", "Price", "RequiredAchievementId", "Type" },
                values: new object[,]
                {
                    { 1001, "{\"id\":\"avatar-eyes-1\",\"kind\":1,\"avatar\":{\"eyes\":0}}", 1, "Oči 1", 0m, null, 1 },
                    { 1002, "{\"id\":\"avatar-eyes-2\",\"kind\":1,\"avatar\":{\"eyes\":1}}", 1, "Oči 2", 300m, null, 1 },
                    { 1003, "{\"id\":\"avatar-expression-1\",\"kind\":1,\"avatar\":{\"expression\":0}}", 1, "Výraz 1", 0m, null, 1 },
                    { 1004, "{\"id\":\"avatar-expression-2\",\"kind\":1,\"avatar\":{\"expression\":1}}", 1, "Výraz 2", 300m, null, 1 },
                    { 1005, "{\"id\":\"avatar-hair-1\",\"kind\":1,\"avatar\":{\"hair\":0}}", 1, "Účes 1", 0m, null, 1 },
                    { 1006, "{\"id\":\"avatar-hair-2\",\"kind\":1,\"avatar\":{\"hair\":1}}", 1, "Účes 2", 300m, null, 1 },
                    { 1007, "{\"id\":\"avatar-hair-none\",\"kind\":1,\"avatar\":{\"hair\":2}}", 1, "Žádné", 0m, null, 1 },
                    { 1008, "{\"id\":\"avatar-accessories-1\",\"kind\":1,\"avatar\":{\"accessories\":0}}", 1, "Brýle 1", 0m, null, 1 },
                    { 1009, "{\"id\":\"avatar-accessories-none\",\"kind\":1,\"avatar\":{\"accessories\":1}}", 1, "Žádné", 0m, null, 1 },
                    { 1010, "{\"id\":\"avatar-beard-1\",\"kind\":1,\"avatar\":{\"beard\":0}}", 1, "Vousy 1", 0m, null, 1 },
                    { 1011, "{\"id\":\"avatar-beard-2\",\"kind\":1,\"avatar\":{\"beard\":1}}", 1, "Vousy 2", 300m, null, 1 },
                    { 1012, "{\"id\":\"avatar-beard-none\",\"kind\":1,\"avatar\":{\"beard\":2}}", 1, "Žádné", 0m, null, 1 },
                    { 1013, "{\"id\":\"avatar-headwear-1\",\"kind\":1,\"avatar\":{\"headwear\":0}}", 1, "Klobouk 1", 0m, null, 1 },
                    { 1014, "{\"id\":\"avatar-headwear-2\",\"kind\":1,\"avatar\":{\"headwear\":1}}", 1, "Klobouk 2", 600m, null, 1 },
                    { 1015, "{\"id\":\"avatar-headwear-none\",\"kind\":1,\"avatar\":{\"headwear\":2}}", 1, "Žádné", 0m, null, 1 },
                    { 1016, "{\"id\":\"avatar-clothing-1\",\"kind\":1,\"avatar\":{\"clothing\":0}}", 1, "Tričko 1", 0m, null, 1 },
                    { 1017, "{\"id\":\"avatar-clothing-2\",\"kind\":1,\"avatar\":{\"clothing\":1}}", 1, "Tričko 2", 300m, null, 1 }
                });

            migrationBuilder.InsertData(
                schema: "eduriam",
                table: "AchievementLevels",
                columns: new[] { "Id", "AchievementId", "Goal", "LevelOrder" },
                values: new object[,]
                {
                    { 1, 1, 10, 1 },
                    { 2, 1, 25, 2 },
                    { 3, 1, 50, 3 },
                    { 4, 1, 100, 4 },
                    { 5, 1, 250, 5 },
                    { 6, 1, 500, 6 },
                    { 7, 1, 1000, 7 },
                    { 8, 2, 1, 1 },
                    { 9, 2, 10, 2 },
                    { 10, 2, 25, 3 },
                    { 11, 2, 50, 4 },
                    { 12, 2, 100, 5 },
                    { 13, 2, 250, 6 },
                    { 14, 2, 500, 7 },
                    { 15, 2, 1000, 8 },
                    { 16, 3, 1, 1 },
                    { 17, 3, 3, 2 },
                    { 18, 3, 5, 3 },
                    { 19, 3, 10, 4 },
                    { 20, 4, 3, 1 },
                    { 21, 4, 7, 2 },
                    { 22, 4, 14, 3 },
                    { 23, 4, 30, 4 },
                    { 24, 4, 50, 5 },
                    { 25, 4, 100, 6 },
                    { 26, 4, 180, 7 },
                    { 27, 4, 365, 8 },
                    { 28, 4, 730, 9 },
                    { 29, 4, 1000, 10 },
                    { 30, 5, 1, 1 },
                    { 31, 5, 3, 2 },
                    { 32, 5, 10, 3 },
                    { 33, 5, 25, 4 },
                    { 34, 5, 50, 5 },
                    { 35, 5, 100, 6 },
                    { 36, 5, 250, 7 },
                    { 37, 6, 1, 1 },
                    { 38, 6, 5, 2 },
                    { 39, 6, 20, 3 },
                    { 40, 6, 50, 4 },
                    { 41, 6, 100, 5 },
                    { 42, 7, 0, 1 },
                    { 43, 7, 1, 2 },
                    { 44, 7, 2, 3 },
                    { 45, 7, 3, 4 },
                    { 46, 7, 4, 5 },
                    { 47, 7, 5, 6 },
                    { 48, 7, 6, 7 },
                    { 49, 7, 7, 8 },
                    { 50, 7, 8, 9 },
                    { 51, 7, 9, 10 },
                    { 52, 8, 1, 1 },
                    { 53, 9, 1, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AchievementLevels_AchievementId_LevelOrder",
                schema: "eduriam",
                table: "AchievementLevels",
                columns: new[] { "AchievementId", "LevelOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Achievements_Type",
                schema: "eduriam",
                table: "Achievements",
                column: "Type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "eduriam",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "eduriam",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "eduriam",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "eduriam",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "eduriam",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "eduriam",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_GoogleId",
                schema: "eduriam",
                table: "AspNetUsers",
                column: "GoogleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "eduriam",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Avatars_UserId",
                schema: "eduriam",
                table: "Avatars",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_UserId",
                schema: "eduriam",
                table: "Certificates",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_UserProductId",
                schema: "eduriam",
                table: "Certificates",
                column: "UserProductId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_AtomId",
                schema: "eduriam",
                table: "Exercises",
                column: "AtomId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedItemReactions_FeedItemId_UserId",
                schema: "eduriam",
                table: "FeedItemReactions",
                columns: new[] { "FeedItemId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeedItemReactions_UserId",
                schema: "eduriam",
                table: "FeedItemReactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedItems_ActorUserId_PublishedAt",
                schema: "eduriam",
                table: "FeedItems",
                columns: new[] { "ActorUserId", "PublishedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_FeedItemSeens_FeedItemId_ViewerUserId",
                schema: "eduriam",
                table: "FeedItemSeens",
                columns: new[] { "FeedItemId", "ViewerUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeedItemSeens_ViewerUserId",
                schema: "eduriam",
                table: "FeedItemSeens",
                column: "ViewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Following_FolloweeId",
                schema: "eduriam",
                table: "Following",
                column: "FolloweeId");

            migrationBuilder.CreateIndex(
                name: "IX_Following_FollowerId",
                schema: "eduriam",
                table: "Following",
                column: "FollowerId");

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_CourseId",
                schema: "eduriam",
                table: "Chapters",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_LeagueTournaments_StartsAtUtc",
                schema: "eduriam",
                table: "LeagueTournaments",
                column: "StartsAtUtc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LearningStatistics_UserId",
                schema: "eduriam",
                table: "LearningStatistics",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonAtoms_AtomId",
                schema: "eduriam",
                table: "LessonAtoms",
                column: "AtomId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonAtoms_LessonId",
                schema: "eduriam",
                table: "LessonAtoms",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_SectionId",
                schema: "eduriam",
                table: "Lessons",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreferences_PreferenceId",
                schema: "eduriam",
                table: "NotificationPreferences",
                column: "PreferenceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Preferences_UserId",
                schema: "eduriam",
                table: "Preferences",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductPreferences_PreferenceId",
                schema: "eduriam",
                table: "ProductPreferences",
                column: "PreferenceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_PrerequisiteProductId",
                schema: "eduriam",
                table: "ProductPrerequisites",
                column: "PrerequisiteProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrerequisites_ProductId_PrerequisiteProductId",
                schema: "eduriam",
                table: "ProductPrerequisites",
                columns: new[] { "ProductId", "PrerequisiteProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductTags_ProductId_Dimension_Value",
                schema: "eduriam",
                table: "ProductTags",
                columns: new[] { "ProductId", "Dimension", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportContexts_ReportId",
                schema: "eduriam",
                table: "ReportContexts",
                column: "ReportId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportContexts_StudyBlockId",
                schema: "eduriam",
                table: "ReportContexts",
                column: "StudyBlockId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_UserId",
                schema: "eduriam",
                table: "Reports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_ChapterId",
                schema: "eduriam",
                table: "Sections",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopItems_RequiredAchievementId",
                schema: "eduriam",
                table: "ShopItems",
                column: "RequiredAchievementId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyBlocks_AtomId",
                schema: "eduriam",
                table: "StudyBlocks",
                column: "AtomId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_ParentProductId_Order",
                schema: "eduriam",
                table: "StudyPathProducts",
                columns: new[] { "ParentProductId", "Order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_ParentProductId_ProductId",
                schema: "eduriam",
                table: "StudyPathProducts",
                columns: new[] { "ParentProductId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudyPathProducts_ProductId",
                schema: "eduriam",
                table: "StudyPathProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyReminderDeliveries_UserId_LocalDate_ReminderType",
                schema: "eduriam",
                table: "StudyReminderDeliveries",
                columns: new[] { "UserId", "LocalDate", "ReminderType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudySessionStatistics_UserId_FinishedAt",
                schema: "eduriam",
                table: "StudySessionStatistics",
                columns: new[] { "UserId", "FinishedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_UserId",
                schema: "eduriam",
                table: "Subscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroups_LeagueTournamentId_Tier_GroupIndex",
                schema: "eduriam",
                table: "TournamentGroups",
                columns: new[] { "LeagueTournamentId", "Tier", "GroupIndex" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroupUsers_LeagueTournamentId_UserId",
                schema: "eduriam",
                table: "TournamentGroupUsers",
                columns: new[] { "LeagueTournamentId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroupUsers_TournamentGroupId_ResultRank",
                schema: "eduriam",
                table: "TournamentGroupUsers",
                columns: new[] { "TournamentGroupId", "ResultRank" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroupUsers_UserId",
                schema: "eduriam",
                table: "TournamentGroupUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAchievements_AchievementId",
                schema: "eduriam",
                table: "UserAchievements",
                column: "AchievementId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAchievements_HighestAchievementLevelId",
                schema: "eduriam",
                table: "UserAchievements",
                column: "HighestAchievementLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAchievements_UserId_AchievementId",
                schema: "eduriam",
                table: "UserAchievements",
                columns: new[] { "UserId", "AchievementId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAtomProgress_AtomId",
                schema: "eduriam",
                table: "UserAtomProgress",
                column: "AtomId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAtomProgress_UserId",
                schema: "eduriam",
                table: "UserAtomProgress",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDeviceTokens_Token",
                schema: "eduriam",
                table: "UserDeviceTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserDeviceTokens_UserId_Token",
                schema: "eduriam",
                table: "UserDeviceTokens",
                columns: new[] { "UserId", "Token" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserChests_ChestId",
                schema: "eduriam",
                table: "UserChests",
                column: "ChestId");

            migrationBuilder.CreateIndex(
                name: "IX_UserChests_LessonId",
                schema: "eduriam",
                table: "UserChests",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_UserChests_UserId_LessonId",
                schema: "eduriam",
                table: "UserChests",
                columns: new[] { "UserId", "LessonId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserLessons_LessonId",
                schema: "eduriam",
                table: "UserLessons",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLessons_UserId",
                schema: "eduriam",
                table: "UserLessons",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotices_UserId_CreatedAt",
                schema: "eduriam",
                table: "UserNotices",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_ProductId",
                schema: "eduriam",
                table: "UserProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProducts_UserId_ProductId",
                schema: "eduriam",
                table: "UserProducts",
                columns: new[] { "UserId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRefreshTokens_RefreshToken",
                schema: "eduriam",
                table: "UserRefreshTokens",
                column: "RefreshToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRefreshTokens_UserId",
                schema: "eduriam",
                table: "UserRefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserShopItems_ShopItemId",
                schema: "eduriam",
                table: "UserShopItems",
                column: "ShopItemId");

            migrationBuilder.CreateIndex(
                name: "IX_UserShopItems_UserId_Id",
                schema: "eduriam",
                table: "UserShopItems",
                columns: new[] { "UserId", "Id" },
                filter: "\"ConsumedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserShopItems_UserId_ShopItemId",
                schema: "eduriam",
                table: "UserShopItems",
                columns: new[] { "UserId", "ShopItemId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Avatars",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Certificates",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Exercises",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "ExternalApiClients",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "FeedItemReactions",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "FeedItemSeens",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Following",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "LearningStatistics",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "LessonAtoms",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "NotificationPreferences",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "ProductPreferences",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "ProductPrerequisites",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "ProductTags",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "ReportContexts",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "StudyPathProducts",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "StudyReminderDeliveries",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "StudySessionStatistics",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Subscriptions",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "TournamentGroupUsers",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserAchievements",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserAtomProgress",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserDeviceTokens",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserChests",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserLessons",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserNotices",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserRefreshTokens",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserShopItems",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AspNetRoles",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "UserProducts",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "FeedItems",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Preferences",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Reports",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "StudyBlocks",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "TournamentGroups",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AchievementLevels",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Chests",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Lessons",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "ShopItems",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "AspNetUsers",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Atoms",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "LeagueTournaments",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Sections",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Achievements",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Chapters",
                schema: "eduriam");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "eduriam");
        }
    }
}
