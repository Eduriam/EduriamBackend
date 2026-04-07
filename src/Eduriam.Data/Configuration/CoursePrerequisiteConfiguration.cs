using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class CoursePrerequisiteConfiguration : IEntityTypeConfiguration<CoursePrerequisite>
{
    public void Configure(EntityTypeBuilder<CoursePrerequisite> builder)
    {
        builder.HasIndex(x => new { x.CourseId, x.PrerequisiteCourseId })
            .IsUnique();

        builder.HasOne(x => x.Course)
            .WithMany(c => c.Prerequisites)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PrerequisiteCourse)
            .WithMany(c => c.RequiredFor)
            .HasForeignKey(x => x.PrerequisiteCourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

