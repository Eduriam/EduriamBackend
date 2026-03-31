using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ReportContextConfiguration : IEntityTypeConfiguration<ReportContext>
{
    public void Configure(EntityTypeBuilder<ReportContext> builder)
    {
        builder.Property(rc => rc.Answer)
            .HasMaxLength(ReportContext.AnswerMaxLength)
            .IsRequired();

        builder.HasOne(rc => rc.StudyBlock)
            .WithMany()
            .HasForeignKey(rc => rc.StudyBlockId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

