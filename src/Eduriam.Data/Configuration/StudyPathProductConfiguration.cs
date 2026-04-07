using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudyPathProductConfiguration : IEntityTypeConfiguration<StudyPathProduct>
{
    public void Configure(EntityTypeBuilder<StudyPathProduct> builder)
    {
        builder.Property(x => x.Order)
            .IsRequired();

        builder.HasIndex(x => new { x.ParentProductId, x.ProductId })
            .IsUnique();

        builder.HasIndex(x => new { x.ParentProductId, x.Order })
            .IsUnique();

        builder.HasOne(x => x.ParentProduct)
            .WithMany(p => p.PathItems)
            .HasForeignKey(x => x.ParentProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.MemberProduct)
            .WithMany(p => p.PathMemberships)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
