
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class CoursePreferencesConfiguration : IEntityTypeConfiguration<CoursePreferences>
{
    public void Configure(EntityTypeBuilder<CoursePreferences> builder)
    {
        builder.Property(x => x.CodingExperience);
        builder.Property(x => x.AreaOfInterest);
        builder.Property(x => x.UserGoal);

        builder.HasOne(x => x.Preferences)
            .WithOne(x => x.Courses)
            .HasForeignKey<CoursePreferences>(x => x.PreferenceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
