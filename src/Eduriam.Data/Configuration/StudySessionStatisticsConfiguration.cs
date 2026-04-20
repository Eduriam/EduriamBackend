using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudySessionStatisticsConfiguration : IEntityTypeConfiguration<StudySessionStatistics>
{
    public void Configure(EntityTypeBuilder<StudySessionStatistics> builder)
    {
        builder.Property(x => x.StartedAt)
            .IsRequired();
        builder.Property(x => x.FinishedAt)
            .IsRequired();
        builder.Property(x => x.SuccessRate)
            .HasPrecision(5, 2)
            .IsRequired();
        builder.Property(x => x.UserId)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(x => x.StudySessionStatistics)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.UserId, x.FinishedAt });
    }
}
