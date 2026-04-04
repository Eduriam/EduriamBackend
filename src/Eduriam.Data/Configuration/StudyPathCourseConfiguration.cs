using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudyPathCourseConfiguration : IEntityTypeConfiguration<StudyPathCourse>
{
    public void Configure(EntityTypeBuilder<StudyPathCourse> builder)
    {
        builder.Property(x => x.Order)
            .IsRequired();

        builder.HasIndex(x => new { x.StudyPathId, x.CourseId })
            .IsUnique();

        builder.HasIndex(x => new { x.StudyPathId, x.Order })
            .IsUnique();

        builder.HasOne(x => x.StudyPath)
            .WithMany(p => p.StudyPathCourses)
            .HasForeignKey(x => x.StudyPathId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Course)
            .WithMany(c => c.StudyPathCourses)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
