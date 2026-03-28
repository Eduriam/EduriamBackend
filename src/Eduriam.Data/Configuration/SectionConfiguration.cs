using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(Section.NameMaxLength);

        builder.Property(s => s.Order)
            .IsRequired();

        builder.HasOne(s => s.Chapter)
            .WithMany(c => c.Sections)
            .HasForeignKey(s => s.ChapterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
