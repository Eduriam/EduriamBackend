using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class CourseTagConfiguration : IEntityTypeConfiguration<CourseTag>
{
    public void Configure(EntityTypeBuilder<CourseTag> builder)
    {
        builder.Property(x => x.Dimension);
        builder.Property(x => x.Value)
            .IsRequired();

        builder.HasIndex(x => new { x.CourseId, x.Dimension, x.Value }).IsUnique();

        builder.HasOne(x => x.Course)
            .WithMany(c => c.CourseTags)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
