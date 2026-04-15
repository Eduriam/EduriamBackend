using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> builder)
    {
        builder.HasIndex(x => x.Type)
            .IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(Achievement.NameMaxLength);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(Achievement.DescriptionMaxLength);

        builder.Property(x => x.Type)
            .IsRequired();
    }
}
