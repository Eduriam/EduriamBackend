using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(Lesson.NameMaxLength);

        builder.Property(l => l.ThumbnailUrl)
            .IsRequired()
            .HasMaxLength(Lesson.ThumbnailUrlMaxLength);

        builder.HasOne(l => l.Section)
            .WithMany(s => s.Lessons)
            .HasForeignKey(l => l.SectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
