using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eduriam.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserNoticeTypeAsInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "eduriam"."UserNotices"
                ALTER COLUMN "Type" TYPE integer
                USING CASE "Type"
                    WHEN 'StreakMilestone' THEN 0
                    WHEN 'STREAK_MILESTONE' THEN 0
                    WHEN 'StreakLost' THEN 1
                    WHEN 'STREAK_LOST' THEN 1
                    WHEN 'StreakSaved' THEN 2
                    WHEN 'STREAK_SAVED' THEN 2
                    WHEN 'LeaguePromoted' THEN 3
                    WHEN 'LEAGUE_PROMOTED' THEN 3
                    WHEN 'LeagueDemoted' THEN 4
                    WHEN 'LEAGUE_DEMOTED' THEN 4
                    WHEN 'AchievementEarned' THEN 5
                    WHEN 'ACHIEVEMENT_EARNED' THEN 5
                    WHEN 'ChestReward' THEN 6
                    WHEN 'CHEST_REWARD' THEN 6
                    WHEN 'FreeTrial' THEN 7
                    WHEN 'FREE_TRIAL' THEN 7
                    WHEN 'FreeTrialEnd' THEN 8
                    WHEN 'FREE_TRIAL_END' THEN 8
                    WHEN 'CourseCompleted' THEN 9
                    WHEN 'COURSE_COMPLETED' THEN 9
                    ELSE 0
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "eduriam"."UserNotices"
                ALTER COLUMN "Type" TYPE character varying(64)
                USING CASE "Type"
                    WHEN 0 THEN 'StreakMilestone'
                    WHEN 1 THEN 'StreakLost'
                    WHEN 2 THEN 'StreakSaved'
                    WHEN 3 THEN 'LeaguePromoted'
                    WHEN 4 THEN 'LeagueDemoted'
                    WHEN 5 THEN 'AchievementEarned'
                    WHEN 6 THEN 'ChestReward'
                    WHEN 7 THEN 'FreeTrial'
                    WHEN 8 THEN 'FreeTrialEnd'
                    WHEN 9 THEN 'CourseCompleted'
                    ELSE 'StreakMilestone'
                END;
                """);
        }
    }
}
