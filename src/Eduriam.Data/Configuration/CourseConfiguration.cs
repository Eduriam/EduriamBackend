using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasOne(c => c.Product)
            .WithOne()
            .HasForeignKey<Course>(c => c.ProductId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
