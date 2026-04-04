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
    }
}
