using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configs
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasMany(u => u.Courses)
            .WithMany(c => c.Users)
            .UsingEntity<UserCourse>();
            builder.HasMany(u => u.Topics)
            .WithMany(t => t.Users)
            .UsingEntity<UserTopic>(
                l => l.HasOne(e => e.Topic).WithMany(e => e.UserTopics), r => r.HasOne(e => e.User).WithMany(e => e.UserTopics));
            builder.HasMany(u => u.Followers)
            .WithMany(u => u.Following)
            .UsingEntity<Following>(
                l => l.HasOne<User>().WithMany().HasForeignKey(e => e.FollowerId),
                r => r.HasOne<User>().WithMany().HasForeignKey(e => e.FolloweeId));
            builder.HasOne(u => u.SelectedCourse)
            .WithMany()
            .HasForeignKey(uc => uc.SelectedCourseId)
            .IsRequired(false);
            builder.HasOne(u => u.Subscription)
            .WithOne(s => s.User)
        .HasForeignKey<Subscription>(s => s.UserId)
        .IsRequired();
        }
    }
}
