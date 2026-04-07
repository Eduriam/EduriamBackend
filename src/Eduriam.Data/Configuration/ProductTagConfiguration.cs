using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ProductTagConfiguration : IEntityTypeConfiguration<ProductTag>
{
    public void Configure(EntityTypeBuilder<ProductTag> builder)
    {
        builder.Property(x => x.Dimension);
        builder.Property(x => x.Value)
            .IsRequired();

        builder.HasIndex(x => new { x.ProductId, x.Dimension, x.Value }).IsUnique();

        builder.HasOne(x => x.Product)
            .WithMany(p => p.ProductTags)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
