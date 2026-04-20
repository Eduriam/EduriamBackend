
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class NotificationPreferencesConfiguration : IEntityTypeConfiguration<NotificationPreferences>
{
    public void Configure(EntityTypeBuilder<NotificationPreferences> builder)
    {
        builder.Property(x => x.DailyPractice);
        builder.Property(x => x.StreakFreezeUsed);
        builder.Property(x => x.LeaderboardStatus);
        builder.Property(x => x.NewFollower);
        builder.Property(x => x.FriendActivity);
        builder.Property(x => x.StudyReminderMinutesBefore);

        builder.HasOne(x => x.Preferences)
            .WithOne(x => x.Notifications)
            .HasForeignKey<NotificationPreferences>(x => x.PreferenceId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
