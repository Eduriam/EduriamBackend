using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudyPathConfiguration : IEntityTypeConfiguration<StudyPath>
{
    public void Configure(EntityTypeBuilder<StudyPath> builder)
    {
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(StudyPath.NameMaxLength);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(StudyPath.DescriptionMaxLength);

        builder.Property(p => p.Category)
            .HasMaxLength(StudyPath.CategoryMaxLength);

        builder.Property(p => p.LogoId)
            .HasMaxLength(StudyPath.LogoIdMaxLength);

        builder.Property(p => p.ShortDescription)
            .HasMaxLength(StudyPath.ShortDescriptionMaxLength);
    }
}
