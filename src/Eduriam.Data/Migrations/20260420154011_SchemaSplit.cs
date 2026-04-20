using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class SchemaSplit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "eduriam");

            migrationBuilder.EnsureSchema(
                name: "caching");

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF to_regclass('public."__EFMigrationsHistory"') IS NOT NULL THEN
                        ALTER TABLE public."__EFMigrationsHistory" SET SCHEMA eduriam;
                    END IF;
                END
                $$;
                """);

            migrationBuilder.RenameTable(
                name: "UserShopItems",
                newName: "UserShopItems",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserRefreshTokens",
                newName: "UserRefreshTokens",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserProducts",
                newName: "UserProducts",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserNotices",
                newName: "UserNotices",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserLessons",
                newName: "UserLessons",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserChests",
                newName: "UserChests",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserDeviceTokens",
                newName: "UserDeviceTokens",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserAtomProgress",
                newName: "UserAtomProgress",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "UserAchievements",
                newName: "UserAchievements",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "TournamentGroupUsers",
                newName: "TournamentGroupUsers",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "TournamentGroups",
                newName: "TournamentGroups",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Subscriptions",
                newName: "Subscriptions",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "StudySessionStatistics",
                newName: "StudySessionStatistics",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "StudyReminderDeliveries",
                newName: "StudyReminderDeliveries",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "StudyPathProducts",
                newName: "StudyPathProducts",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "StudyBlocks",
                newName: "StudyBlocks",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "ShopItems",
                newName: "ShopItems",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Sections",
                newName: "Sections",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Reports",
                newName: "Reports",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "ReportContexts",
                newName: "ReportContexts",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "ProductTags",
                newName: "ProductTags",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "Products",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "ProductPrerequisites",
                newName: "ProductPrerequisites",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "ProductPreferences",
                newName: "ProductPreferences",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Preferences",
                newName: "Preferences",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "NotificationPreferences",
                newName: "NotificationPreferences",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Lessons",
                newName: "Lessons",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "LessonAtoms",
                newName: "LessonAtoms",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "LearningStatistics",
                newName: "LearningStatistics",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "LeagueTournaments",
                newName: "LeagueTournaments",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Chests",
                newName: "Chests",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Chapters",
                newName: "Chapters",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Following",
                newName: "Following",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "FeedItemSeens",
                newName: "FeedItemSeens",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "FeedItems",
                newName: "FeedItems",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "FeedItemReactions",
                newName: "FeedItemReactions",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "ExternalApiClients",
                newName: "ExternalApiClients",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Exercises",
                newName: "Exercises",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Certificates",
                newName: "Certificates",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Avatars",
                newName: "Avatars",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Atoms",
                newName: "Atoms",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "AspNetUserTokens",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "AspNetUsers",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "AspNetUserRoles",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "AspNetUserLogins",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "AspNetUserClaims",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "AspNetRoles",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "AspNetRoleClaims",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "Achievements",
                newName: "Achievements",
                newSchema: "eduriam");

            migrationBuilder.RenameTable(
                name: "AchievementLevels",
                newName: "AchievementLevels",
                newSchema: "eduriam");

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF to_regclass('public.cache') IS NOT NULL THEN
                        ALTER TABLE public.cache SET SCHEMA caching;
                    END IF;
                END
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "UserShopItems",
                schema: "eduriam",
                newName: "UserShopItems");

            migrationBuilder.RenameTable(
                name: "UserRefreshTokens",
                schema: "eduriam",
                newName: "UserRefreshTokens");

            migrationBuilder.RenameTable(
                name: "UserProducts",
                schema: "eduriam",
                newName: "UserProducts");

            migrationBuilder.RenameTable(
                name: "UserNotices",
                schema: "eduriam",
                newName: "UserNotices");

            migrationBuilder.RenameTable(
                name: "UserLessons",
                schema: "eduriam",
                newName: "UserLessons");

            migrationBuilder.RenameTable(
                name: "UserChests",
                schema: "eduriam",
                newName: "UserChests");

            migrationBuilder.RenameTable(
                name: "UserDeviceTokens",
                schema: "eduriam",
                newName: "UserDeviceTokens");

            migrationBuilder.RenameTable(
                name: "UserAtomProgress",
                schema: "eduriam",
                newName: "UserAtomProgress");

            migrationBuilder.RenameTable(
                name: "UserAchievements",
                schema: "eduriam",
                newName: "UserAchievements");

            migrationBuilder.RenameTable(
                name: "TournamentGroupUsers",
                schema: "eduriam",
                newName: "TournamentGroupUsers");

            migrationBuilder.RenameTable(
                name: "TournamentGroups",
                schema: "eduriam",
                newName: "TournamentGroups");

            migrationBuilder.RenameTable(
                name: "Subscriptions",
                schema: "eduriam",
                newName: "Subscriptions");

            migrationBuilder.RenameTable(
                name: "StudySessionStatistics",
                schema: "eduriam",
                newName: "StudySessionStatistics");

            migrationBuilder.RenameTable(
                name: "StudyReminderDeliveries",
                schema: "eduriam",
                newName: "StudyReminderDeliveries");

            migrationBuilder.RenameTable(
                name: "StudyPathProducts",
                schema: "eduriam",
                newName: "StudyPathProducts");

            migrationBuilder.RenameTable(
                name: "StudyBlocks",
                schema: "eduriam",
                newName: "StudyBlocks");

            migrationBuilder.RenameTable(
                name: "ShopItems",
                schema: "eduriam",
                newName: "ShopItems");

            migrationBuilder.RenameTable(
                name: "Sections",
                schema: "eduriam",
                newName: "Sections");

            migrationBuilder.RenameTable(
                name: "Reports",
                schema: "eduriam",
                newName: "Reports");

            migrationBuilder.RenameTable(
                name: "ReportContexts",
                schema: "eduriam",
                newName: "ReportContexts");

            migrationBuilder.RenameTable(
                name: "ProductTags",
                schema: "eduriam",
                newName: "ProductTags");

            migrationBuilder.RenameTable(
                name: "Products",
                schema: "eduriam",
                newName: "Products");

            migrationBuilder.RenameTable(
                name: "ProductPrerequisites",
                schema: "eduriam",
                newName: "ProductPrerequisites");

            migrationBuilder.RenameTable(
                name: "ProductPreferences",
                schema: "eduriam",
                newName: "ProductPreferences");

            migrationBuilder.RenameTable(
                name: "Preferences",
                schema: "eduriam",
                newName: "Preferences");

            migrationBuilder.RenameTable(
                name: "NotificationPreferences",
                schema: "eduriam",
                newName: "NotificationPreferences");

            migrationBuilder.RenameTable(
                name: "Lessons",
                schema: "eduriam",
                newName: "Lessons");

            migrationBuilder.RenameTable(
                name: "LessonAtoms",
                schema: "eduriam",
                newName: "LessonAtoms");

            migrationBuilder.RenameTable(
                name: "LearningStatistics",
                schema: "eduriam",
                newName: "LearningStatistics");

            migrationBuilder.RenameTable(
                name: "LeagueTournaments",
                schema: "eduriam",
                newName: "LeagueTournaments");

            migrationBuilder.RenameTable(
                name: "Chests",
                schema: "eduriam",
                newName: "Chests");

            migrationBuilder.RenameTable(
                name: "Chapters",
                schema: "eduriam",
                newName: "Chapters");

            migrationBuilder.RenameTable(
                name: "Following",
                schema: "eduriam",
                newName: "Following");

            migrationBuilder.RenameTable(
                name: "FeedItemSeens",
                schema: "eduriam",
                newName: "FeedItemSeens");

            migrationBuilder.RenameTable(
                name: "FeedItems",
                schema: "eduriam",
                newName: "FeedItems");

            migrationBuilder.RenameTable(
                name: "FeedItemReactions",
                schema: "eduriam",
                newName: "FeedItemReactions");

            migrationBuilder.RenameTable(
                name: "ExternalApiClients",
                schema: "eduriam",
                newName: "ExternalApiClients");

            migrationBuilder.RenameTable(
                name: "Exercises",
                schema: "eduriam",
                newName: "Exercises");

            migrationBuilder.RenameTable(
                name: "Certificates",
                schema: "eduriam",
                newName: "Certificates");

            migrationBuilder.RenameTable(
                name: "Avatars",
                schema: "eduriam",
                newName: "Avatars");

            migrationBuilder.RenameTable(
                name: "Atoms",
                schema: "eduriam",
                newName: "Atoms");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "eduriam",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "eduriam",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "eduriam",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "eduriam",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "eduriam",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "eduriam",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "eduriam",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "Achievements",
                schema: "eduriam",
                newName: "Achievements");

            migrationBuilder.RenameTable(
                name: "AchievementLevels",
                schema: "eduriam",
                newName: "AchievementLevels");

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF to_regclass('caching.cache') IS NOT NULL THEN
                        ALTER TABLE caching.cache SET SCHEMA public;
                    END IF;
                END
                $$;
                """);

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF to_regclass('eduriam."__EFMigrationsHistory"') IS NOT NULL THEN
                        ALTER TABLE eduriam."__EFMigrationsHistory" SET SCHEMA public;
                    END IF;
                END
                $$;
                """);
        }
    }
}
