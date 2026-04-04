using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class FeedItemSeenConfiguration : IEntityTypeConfiguration<FeedItemSeen>
{
    public void Configure(EntityTypeBuilder<FeedItemSeen> builder)
    {
        builder.HasOne(x => x.FeedItem)
            .WithMany(f => f.Seens)
            .HasForeignKey(x => x.FeedItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Viewer)
            .WithMany()
            .HasForeignKey(x => x.ViewerUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.FeedItemId, x.ViewerUserId })
            .IsUnique();
    }
}
