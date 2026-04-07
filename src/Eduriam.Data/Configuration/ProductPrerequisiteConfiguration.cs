using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ProductPrerequisiteConfiguration : IEntityTypeConfiguration<ProductPrerequisite>
{
    public void Configure(EntityTypeBuilder<ProductPrerequisite> builder)
    {
        builder.HasIndex(x => new { x.ProductId, x.PrerequisiteProductId })
            .IsUnique();

        builder.HasOne(x => x.Product)
            .WithMany(p => p.Prerequisites)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PrerequisiteProduct)
            .WithMany(p => p.RequiredFor)
            .HasForeignKey(x => x.PrerequisiteProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
