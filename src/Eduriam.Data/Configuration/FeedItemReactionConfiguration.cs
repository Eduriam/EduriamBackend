using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class FeedItemReactionConfiguration : IEntityTypeConfiguration<FeedItemReaction>
{
    public void Configure(EntityTypeBuilder<FeedItemReaction> builder)
    {
        builder.Property(x => x.ReactedAt)
            .IsRequired();

        builder.HasOne(x => x.FeedItem)
            .WithMany(f => f.Reactions)
            .HasForeignKey(x => x.FeedItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.FeedItemId, x.UserId })
            .IsUnique();
    }
}
