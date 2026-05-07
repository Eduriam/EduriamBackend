using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class UserShopItemConfiguration : IEntityTypeConfiguration<UserShopItem>
{
    public void Configure(EntityTypeBuilder<UserShopItem> builder)
    {
        builder.HasOne(x => x.User)
            .WithMany(u => u.UserShopItems)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ShopItem)
            .WithMany(s => s.UserShopItems)
            .HasForeignKey(x => x.ShopItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.ShopItemId });

        builder.HasIndex(x => new { x.UserId, x.Id })
            .HasFilter("\"ConsumedAt\" IS NULL");

        builder.Property(x => x.PurchasedAt)
            .IsRequired();
    }
}
