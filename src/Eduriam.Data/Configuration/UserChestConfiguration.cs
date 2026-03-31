using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class UserChestConfiguration : IEntityTypeConfiguration<UserChest>
{
    public void Configure(EntityTypeBuilder<UserChest> builder)
    {
        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Chest)
            .WithMany(c => c.UserChests)
            .HasForeignKey(x => x.ChestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Lesson)
            .WithMany()
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.LessonId })
            .IsUnique();

        builder.Property(x => x.AwardedAt)
            .IsRequired();
    }
}

