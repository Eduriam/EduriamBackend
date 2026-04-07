using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudyPathConfiguration : IEntityTypeConfiguration<StudyPath>
{
    public void Configure(EntityTypeBuilder<StudyPath> builder)
    {
        builder.HasOne(p => p.Product)
            .WithOne()
            .HasForeignKey<StudyPath>(p => p.ProductId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
