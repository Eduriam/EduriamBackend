using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.UserName)
            .HasMaxLength(User.UserNameMaxLength);

        builder.Property(u => u.Email)
            .HasMaxLength(User.EmailMaxLength);

        builder.Property(u => u.FirstName)
            .HasMaxLength(User.FirstNameMaxLength);

        builder.Property(u => u.LastName)
            .HasMaxLength(User.LastNameMaxLength);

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

        builder.HasOne(u => u.Subscription)
            .WithOne(s => s.User)
            .HasForeignKey<Subscription>(s => s.UserId)
            .IsRequired();
    }
}
