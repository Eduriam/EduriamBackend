using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class AchievementLevelConfiguration : IEntityTypeConfiguration<AchievementLevel>
{
    public void Configure(EntityTypeBuilder<AchievementLevel> builder)
    {
        builder.HasOne(x => x.Achievement)
            .WithMany(a => a.Levels)
            .HasForeignKey(x => x.AchievementId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.AchievementId, x.LevelOrder })
            .IsUnique();

        builder.Property(x => x.Goal)
            .IsRequired();

        builder.Property(x => x.LevelOrder)
            .IsRequired();
    }
}
