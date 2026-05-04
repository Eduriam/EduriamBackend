using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Type)
            .IsRequired();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Product.NameMaxLength);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(Product.DescriptionMaxLength);

        builder.Property(p => p.ThumbnailUrl)
            .IsRequired();

        builder.Property(p => p.Category)
            .HasMaxLength(Product.CategoryMaxLength);

        builder.Property(p => p.LogoId)
            .IsRequired()
            .HasMaxLength(Product.LogoIdMaxLength);

        builder.Property(p => p.ShortDescription)
            .HasMaxLength(Product.ShortDescriptionMaxLength);
    }
}
