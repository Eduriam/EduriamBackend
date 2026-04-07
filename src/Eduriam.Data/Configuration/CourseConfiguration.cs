using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(Course.NameMaxLength);

        builder.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(Course.DescriptionMaxLength);

        builder.Property(c => c.Category)
            .HasMaxLength(Course.CategoryMaxLength);

        builder.Property(c => c.LogoId)
            .HasMaxLength(Course.LogoIdMaxLength);

        builder.Property(c => c.ShortDescription)
            .HasMaxLength(Course.ShortDescriptionMaxLength);
    }
}
