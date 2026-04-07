using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class UserProductConfiguration : IEntityTypeConfiguration<UserProduct>
{
    public void Configure(EntityTypeBuilder<UserProduct> builder)
    {
        builder.HasOne(up => up.User)
            .WithMany(u => u.UserProducts)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(up => up.Product)
            .WithMany(p => p.UserProducts)
            .HasForeignKey(up => up.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(up => up.Course)
            .WithMany(c => c.UserProducts)
            .HasForeignKey(up => up.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(up => up.StudyPath)
            .WithMany(sp => sp.UserProducts)
            .HasForeignKey(up => up.StudyPathId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(up => new { up.UserId, up.ProductId })
            .IsUnique();
    }
}

