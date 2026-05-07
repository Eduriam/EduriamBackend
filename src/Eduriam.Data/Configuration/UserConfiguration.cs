using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.CurrentLeague);

        builder.HasIndex(u => u.GoogleId)
            .IsUnique();

        builder.Property(u => u.UserName)
            .HasMaxLength(User.UserNameMaxLength);

        builder.Property(u => u.Email)
            .HasMaxLength(User.EmailMaxLength)
            .IsRequired();

        builder.Property(u => u.Name)
            .HasMaxLength(User.NameMaxLength);

        builder.Property(u => u.StreakTimeZoneId)
            .HasMaxLength(User.StreakTimeZoneIdMaxLength);

        builder.HasMany(u => u.Followers)
            .WithMany(u => u.Following)
            .UsingEntity<UserFollow>(
                j => j.HasOne(uf => uf.Follower)
                      .WithMany()
                      .HasForeignKey(uf => uf.FollowerId)
                      .OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne(uf => uf.Followee)
                      .WithMany()
                      .HasForeignKey(uf => uf.FolloweeId)
                      .OnDelete(DeleteBehavior.Restrict)
            );

        builder.HasMany(u => u.Subscriptions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId)
            .IsRequired();

        builder.HasOne(x => x.Preferences)
            .WithOne(p => p.User)
            .HasForeignKey<Preferences>(p => p.UserId)
            .IsRequired(false);
    }
}
