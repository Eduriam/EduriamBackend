using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudyBlockConfiguration : IEntityTypeConfiguration<StudyBlock>
{
    public void Configure(EntityTypeBuilder<StudyBlock> builder)
    {
        builder.Property(x => x.Content)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasOne(x => x.Atom)
            .WithMany(a => a.StudyBlocks)
            .HasForeignKey(x => x.AtomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
