using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ShopItemConfiguration : IEntityTypeConfiguration<ShopItem>
{
    public void Configure(EntityTypeBuilder<ShopItem> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ShopItem.NameMaxLength);

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.ImageJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.HasOne(x => x.RequiredAchievement)
            .WithMany(a => a.ShopItemsRequiringThis)
            .HasForeignKey(x => x.RequiredAchievementId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
